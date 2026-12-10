using Microsoft.EntityFrameworkCore;
using StudyPlanner.Application.HocTap;
using StudyPlanner.Application.CanhBao;
using StudyPlanner.Domain.Enums;
using StudyPlanner.Infrastructure.Data;

namespace StudyPlanner.Infrastructure.CanhBao;

public sealed record ThongBaoResponse(int Ma, int MaNhiemVu, string TieuDe, string TenNhiemVu,
    string NoiDung, DateTimeOffset? HanHieuLuc, int? MaHocKy, string? TenHocKy, int? MaMonHoc,
    string? TenMonHoc, bool QuaHan, bool DaHoanThanh, DateTimeOffset NgayPhat, DateTimeOffset? NgayDoc);
public sealed record HopThongBaoResponse(IReadOnlyList<ThongBaoResponse> DanhSach, int Trang,
    int KichThuocTrang, int TongSo, int TongChuaDoc, string MuiGio, DateTimeOffset DocDenLuc)
{
    public IReadOnlyList<ThongBaoResponse> NhacMoi { get; init; } = [];
}

public sealed class ThongBaoService(ApplicationDbContext db, IHocTapStore store, TimeProvider clock)
{
    private async Task<Domain.Entities.NguoiDung> DongBoTrongGiaoDich(int owner, CancellationToken ct)
    {
        // Dùng cùng khóa dòng tài khoản với thao tác nhiệm vụ để tiến trình nền, lượt đọc và cập nhật chạy lần lượt.
        var user = await store.NguoiDungAsync(owner, true, ct);
        var tasks = await db.DanhSachNhiemVu.Where(x => x.MaNguoiDung == owner).ToListAsync(ct);
        var rows = await db.DanhSachThongBao.Where(x => x.MaNguoiDung == owner && x.MaLichNhac == null).ToListAsync(ct);
        var schedules = await db.DanhSachLichNhac.IgnoreQueryFilters().Where(x => x.NhiemVu.MaNguoiDung == owner)
            .Include(x => x.ThongBao).ToListAsync(ct);
        var now = clock.GetUtcNow();
        db.DanhSachThongBao.AddRange(QuyTacThongBao.DongBo(tasks, rows, user, now));
        db.DanhSachLichNhac.AddRange(QuyTacLichNhac.DongBo(tasks, schedules, now));
        await db.SaveChangesAsync(ct);
        return user;
    }

    public async Task DongBoAsync(int owner, CancellationToken ct)
    {
        await using var tx = await store.BatDauAsync(true, ct);
        await DongBoTrongGiaoDich(owner, ct);
        await tx.CommitAsync(ct);
    }

    public async Task<HopThongBaoResponse> DanhSachAsync(int owner, bool chuaDoc, int trang, int kichThuocTrang, CancellationToken ct)
    {
        if (trang < 1 || kichThuocTrang is < 1 or > 50 || (long)(trang - 1) * kichThuocTrang > int.MaxValue)
            throw new HocTapException(400, "VALIDATION_ERROR", "Phân trang thông báo không hợp lệ.");
        await using var tx = await store.BatDauAsync(true, ct);
        var user = await DongBoTrongGiaoDich(owner, ct);
        var delivered = db.DanhSachThongBao.Where(x => x.MaNguoiDung == owner && x.NhiemVu.MaNguoiDung == owner && x.TrangThaiPhat == TrangThaiPhatThongBao.Delivered);
        var query = delivered;
        var unread = await query.CountAsync(x => x.NgayDoc == null, ct);
        if (chuaDoc) query = query.Where(x => x.NgayDoc == null);
        var total = await query.CountAsync(ct);
        var rows = await Chieu(query.OrderByDescending(x => x.NgayPhat).ThenByDescending(x => x.Ma)
            .Skip((trang - 1) * kichThuocTrang).Take(kichThuocTrang)).Select(x => x.Item).ToListAsync(ct);
        var nodes = await db.DanhSachNhiemVu.Where(x => x.MaNguoiDung == owner).ToDictionaryAsync(x => x.Ma, ct);
        var parents = nodes.Values.Select(x => x.MaNhiemVuCha).ToHashSet();
        var cutoff = clock.GetUtcNow();
        var earliest = cutoff - QuyTacLichNhac.DoTreKiemTra;
        var recent = await Chieu(delivered.Where(x => x.MaLichNhac != null && x.NgayDoc == null &&
                x.NgayPhat >= earliest && x.NhiemVu.TienDo < 100 && x.NhiemVu.TrangThai != TrangThaiNhiemVu.Completed)
            .OrderByDescending(x => x.NgayPhat).ThenByDescending(x => x.Ma)).ToListAsync(ct);
        ThongBaoResponse GanHan(ThongBaoResponse item) =>
            item with { HanHieuLuc = QuyTacCay.HanHieuLuc(nodes[item.MaNhiemVu], nodes).Han };
        var result = rows.Select(GanHan).ToArray();
        // A delivered reminder stays in the inbox even if its schedule is edited or removed.
        var popup = recent.Select(row => row with { Item = GanHan(row.Item) })
            .Where(row => row.NhacTruocPhut is int offset && !parents.Contains(row.Item.MaNhiemVu) &&
                nodes[row.Item.MaNhiemVu].MocNhacTruocPhut?.Contains(offset) == true &&
                row.Item.HanHieuLuc is { } due && due >= earliest && due.AddMinutes(-offset) == row.ThoiDiemNhac)
            .Take(10).Select(row => row.Item).ToArray();
        await tx.CommitAsync(ct);
        return new(result, trang, kichThuocTrang, total, unread, user.MuiGio, cutoff)
        {
            NhacMoi = popup,
        };
    }

    private sealed record ThongBaoCoMoc(ThongBaoResponse Item, int? NhacTruocPhut, DateTimeOffset ThoiDiemNhac);

    private static IQueryable<ThongBaoCoMoc> Chieu(IQueryable<Domain.Entities.ThongBao> rows) =>
        rows.Select(x => new ThongBaoCoMoc(new ThongBaoResponse(x.Ma, x.MaNhiemVu, x.TieuDe, x.NhiemVu.TieuDe,
            x.NoiDung, null, x.NhiemVu.MaHocKy, x.NhiemVu.HocKy == null ? null : x.NhiemVu.HocKy.Ten,
            x.NhiemVu.MaMonHoc, x.NhiemVu.MonHoc == null ? null : x.NhiemVu.MonHoc.Ten,
            x.TieuDe == QuyTacThongBao.QuaHan, x.NhiemVu.TrangThai == TrangThaiNhiemVu.Completed,
            x.NgayPhat!.Value, x.NgayDoc), x.LichNhac == null ? null : x.LichNhac.NhacTruocPhut, x.ThoiDiemNhac));

    public async Task DocAsync(int owner, int id, DateTimeOffset ngayPhat, CancellationToken ct)
    {
        await using var tx = await store.BatDauAsync(true, ct);
        await DongBoTrongGiaoDich(owner, ct);
        var row = await db.DanhSachThongBao.SingleOrDefaultAsync(x => x.Ma == id && x.MaNguoiDung == owner && x.NhiemVu.MaNguoiDung == owner && x.TrangThaiPhat == TrangThaiPhatThongBao.Delivered, ct)
            ?? throw new HocTapException(404, "RESOURCE_NOT_FOUND", "Thông báo không còn tồn tại.");
        if (row.NgayPhat != ngayPhat) throw new HocTapException(409, "NOTIFICATION_CHANGED", "Thông báo đã thay đổi. Hãy tải lại danh sách.");
        row.NgayDoc ??= clock.GetUtcNow() < row.NgayPhat ? row.NgayPhat : clock.GetUtcNow();
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
    }

    public async Task DocTatCaAsync(int owner, DateTimeOffset docDenLuc, CancellationToken ct)
    {
        if (docDenLuc > clock.GetUtcNow()) throw new HocTapException(400, "VALIDATION_ERROR", "Mốc đọc thông báo không hợp lệ.");
        await using var tx = await store.BatDauAsync(true, ct);
        await DongBoTrongGiaoDich(owner, ct);
        var now = clock.GetUtcNow();
        await db.DanhSachThongBao.Where(x => x.MaNguoiDung == owner && x.NhiemVu.MaNguoiDung == owner && x.TrangThaiPhat == TrangThaiPhatThongBao.Delivered && x.NgayDoc == null && x.NgayPhat <= docDenLuc)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.NgayDoc, now).SetProperty(x => x.NgayCapNhat, now), ct);
        await tx.CommitAsync(ct);
    }
}
