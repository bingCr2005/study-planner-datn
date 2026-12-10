using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using StudyPlanner.Application.Administration;
using StudyPlanner.Domain.Entities;
using StudyPlanner.Domain.Enums;
namespace StudyPlanner.Application.HocTap;

// Mỗi thay đổi dùng chung một giao dịch cho cây nhiệm vụ, phiên học, nhắc hạn, lịch sử và phiên bản nguồn.
public sealed class NhiemVuService(IHocTapStore store, HocTapDieuPhoi dieuPhoi, TimeProvider clock)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
    public async Task<HocTapResponse<PhanTrangResponse<NhiemVuResponse>>> DanhSachAsync(int chu, DanhSachNhiemVuRequest q, CancellationToken ct)
    {
        Validate(q);
        if ((q.Loai.HasValue && !Enum.IsDefined(q.Loai.Value)) || (q.MucDoUuTien.HasValue && !Enum.IsDefined(q.MucDoUuTien.Value)) || (q.TrangThai.HasValue && !Enum.IsDefined(q.TrangThai.Value))) throw Invalid("Giá trị enum bộ lọc không hợp lệ.");
        if (!new[] { "all", "today", "upcoming", "inbox", "completed", "overdue", "undated" }.Contains(q.CheDo) ||
            !new[] { "due", "priority", "progress", "created", "completed" }.Contains(q.SapXep) ||
            q.PhamVi is not (null or "academic" or "personal")) throw Invalid("Bộ lọc/sắp xếp không hợp lệ.");
        if ((long)(q.Trang - 1) * q.KichThuocTrang > int.MaxValue) throw Invalid("Trang quá lớn.");
        if (q.TuHan.HasValue && q.DenHan.HasValue && q.TuHan >= q.DenHan) throw Invalid("Khoảng hạn không hợp lệ.");
        if (q.KhoangHoanThanh is not (null or "today" or "yesterday" or "last7") ||
            (q.NgayHoanThanh.HasValue && q.KhoangHoanThanh is not null) ||
            (q.CheDo != "completed" && (q.NgayHoanThanh.HasValue || q.KhoangHoanThanh is not null)))
            throw Invalid("Bộ lọc ngày hoàn thành không hợp lệ.");
        if (q.NgayHoanThanh is { } requestedDate &&
            (requestedDate <= DateOnly.MinValue || requestedDate >= DateOnly.MaxValue.AddDays(-1)))
            throw Invalid("Ngày hoàn thành nằm ngoài khoảng hỗ trợ.");
        await using var tx = await dieuPhoi.MoAsync(chu, null, false, ct); var now = clock.GetUtcNow();
        await PhamViAsync(chu, q.MaHocKy, q.MaMonHoc, ct);
        var query = store.TruyVan<NhiemVu>().Where(x => x.MaNguoiDung == chu);
        var ghimTruoc = q.GhimTruoc && q.CheDo != "completed" && q.TrangThai != TrangThaiNhiemVu.Completed;
        var leaves = q.ChiLa || q.CheDo is "today" or "upcoming" or "overdue" or "undated";
        if (leaves) query = query.Where(x => !x.DanhSachNhiemVuCon.Any());
        else if (q.CheDo != "completed" && q.TrangThai != TrangThaiNhiemVu.Completed)
            query = query.Where(x => (ghimTruoc && x.DaGhim) || x.MaNhiemVuCha == null || x.NhiemVuCha!.TrangThai == TrangThaiNhiemVu.Completed);
        if (q.MaHocKy.HasValue) query = query.Where(x => x.MaHocKy == q.MaHocKy);
        if (q.MaMonHoc.HasValue) query = query.Where(x => x.MaMonHoc == q.MaMonHoc);
        if (q.PhamVi == "academic") query = query.Where(x => x.MaHocKy != null || x.MaMonHoc != null);
        if (q.PhamVi == "personal") query = query.Where(x => x.MaHocKy == null && x.MaMonHoc == null);
        if (q.Loai.HasValue) query = query.Where(x => x.Loai == q.Loai);
        if (q.MucDoUuTien.HasValue) query = query.Where(x => x.MucDoUuTien == q.MucDoUuTien);
        if (q.CheDo == "completed") query = query.Where(x => x.TrangThai == TrangThaiNhiemVu.Completed);
        else if (q.TrangThai.HasValue) query = query.Where(x => x.TrangThai == q.TrangThai);
        else query = query.Where(x => x.TrangThai != TrangThaiNhiemVu.Completed);
        if (q.NgayHoanThanh.HasValue || q.KhoangHoanThanh is not null)
        {
            var zone = QuyTacThoiGian.MuiGio(tx.NguoiDung.MuiGio);
            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
            var last = q.NgayHoanThanh ?? (q.KhoangHoanThanh == "yesterday" ? today.AddDays(-1) : today);
            var first = q.KhoangHoanThanh == "last7" ? last.AddDays(-6) : last;
            var from = QuyTacThoiGian.Utc(first, TimeOnly.MinValue, zone);
            var until = QuyTacThoiGian.Utc(last.AddDays(1), TimeOnly.MinValue, zone);
            query = query.Where(x => x.NgayHoanThanh >= from && x.NgayHoanThanh < until);
        }
        var keyword = q.TuKhoa?.Trim();
        if (!string.IsNullOrEmpty(keyword))
        {
            var upperKeyword = keyword.ToUpperInvariant();
            // Giữ phép tìm nguyên văn để từ có dấu vẫn khớp khi quy tắc đối chiếu của cơ sở dữ liệu chỉ đổi hoa ASCII.
            query = query.Where(x => x.TieuDe.Contains(keyword) || x.TieuDe.ToUpper().Contains(upperKeyword) ||
                (x.MoTa != null && (x.MoTa.Contains(keyword) || x.MoTa.ToUpper().Contains(upperKeyword))));
        }
        if (q.CheDo == "inbox") query = query.Where(x => x.MaHocKy == null && x.MaMonHoc == null);
        if (q.CheDo is "today" or "upcoming")
        {
            var zone = QuyTacThoiGian.MuiGio(tx.NguoiDung.MuiGio);
            var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
            query = QuyTacCay.LocHan(query, QuyTacThoiGian.Utc(date, TimeOnly.MinValue, zone),
                QuyTacThoiGian.Utc(date.AddDays(q.CheDo == "today" ? 1 : 7), TimeOnly.MinValue, zone));
        }
        if (q.CheDo == "overdue") query = QuyTacCay.LocHan(query, null, now);
        if (q.CheDo == "undated") query = QuyTacCay.LocHan(query, null, null, true);
        query = QuyTacCay.LocHan(query, q.TuHan, q.DenHan);
        var count = await store.DemAsync(query, ct);
        var pinOrder = ghimTruoc ? query.OrderByDescending(x => x.DaGhim) : null;
        IOrderedQueryable<NhiemVu> TangDan<T>(Expression<Func<NhiemVu, T>> key) =>
            pinOrder is null ? query.OrderBy(key) : pinOrder.ThenBy(key);
        IOrderedQueryable<NhiemVu> GiamDan<T>(Expression<Func<NhiemVu, T>> key) =>
            pinOrder is null ? query.OrderByDescending(key) : pinOrder.ThenByDescending(key);
        var ordered = q.SapXep switch
        {
            "priority" => GiamDan(x => x.MucDoUuTien == MucDoUuTienNhiemVu.High ? 2 : x.MucDoUuTien == MucDoUuTienNhiemVu.Medium ? 1 : 0),
            "progress" => GiamDan(x => x.TienDo),
            "created" => GiamDan(x => x.NgayTao),
            "completed" => GiamDan(x => x.NgayHoanThanh.HasValue).ThenByDescending(x => x.NgayHoanThanh),
            _ => TangDan(QuyTacCay.BieuThucHan)
        };
        var page = await store.DanhSachAsync(ordered.ThenBy(x => x.Ma).Skip((q.Trang - 1) * q.KichThuocTrang).Take(q.KichThuocTrang), ct);
        var cache = new Dictionary<int, List<NhiemVu>>(); var result = new List<NhiemVuResponse>();
        foreach (var n in page)
        {
            var tree = cache.Values.FirstOrDefault(x => x.Any(v => v.Ma == n.Ma)) ?? await store.CayAsync(chu, n.Ma, ct);
            cache.TryAdd(tree[0].Ma, tree); result.Add(Dto(n, tree, now));
        }
        await tx.CommitAsync(false, ct); return new(tx.NguoiDung.PhienBanLapLich, new(result, q.Trang, q.KichThuocTrang, count));
    }
    public async Task<HocTapResponse<NhiemVuResponse>> ChiTietAsync(int chu, int ma, CancellationToken ct)
    {
        await using var tx = await dieuPhoi.MoAsync(chu, null, false, ct); var tree = await store.CayAsync(chu, ma, ct);
        return new(tx.NguoiDung.PhienBanLapLich, Dto(tree.Single(x => x.Ma == ma), tree, clock.GetUtcNow()));
    }
    public async Task<HocTapResponse<IReadOnlyList<NhiemVuResponse>>> CayAsync(int chu, int ma, CancellationToken ct)
    {
        await using var tx = await dieuPhoi.MoAsync(chu, null, false, ct); var tree = await store.CayAsync(chu, ma, ct); var now = clock.GetUtcNow();
        return new(tx.NguoiDung.PhienBanLapLich, Nhanh(tree, ma).Select(x => Dto(x, tree, now)).ToArray());
    }
    public async Task<HocTapResponse<NhiemVuResponse>> GhimAsync(int chu, int ma, long version, GhimNhiemVuRequest request, CancellationToken ct)
    {
        await using var tx = await dieuPhoi.MoAsync(chu, version, true, ct);
        var tree = await store.CayAsync(chu, ma, ct);
        var task = tree.Single(x => x.Ma == ma);
        var changed = task.DaGhim != request.DaGhim;
        task.DaGhim = request.DaGhim;
        // Ghim là tùy chọn hiển thị. Chỉ lưu cờ và phiên bản để đồng bộ danh sách.
        await tx.CommitAsync(changed, ct);
        return new(tx.NguoiDung.PhienBanLapLich, Dto(task, tree, clock.GetUtcNow()));
    }
    public async Task<HocTapResponse<NhiemVuResponse>> ThemAsync(int chu, long version, NhiemVuRequest r, CancellationToken ct)
    {
        KiemTra(r); await using var tx = await dieuPhoi.MoAsync(chu, version, true, ct);
        var scope = await PhamViAsync(chu, r.MaHocKy, r.MaMonHoc, ct); var now = clock.GetUtcNow();
        var n = new NhiemVu { MaNguoiDung = chu, NgayTao = now, NgayCapNhat = now };
        Gan(n, r, scope); GanChecklist(n, r.Checklist, now); store.Them(n); await store.LuuAsync(ct);
        // Sự kiện mới có giờ có thể làm mất tính hợp lệ của các phiên dự kiến đã đặt.
        var changed = await PhienBiAnhHuongAsync(chu, [n], [], [n.Ma], now, ct, new HashSet<int>{n.Ma});
        await XuLyPhienAsync(changed, r.HuyPhienLienQuan, false, now, ct);
        GhiLichSu(n, null, Snapshot(n), HanhDongLichSuNhiemVu.Created, "User", now);
        await tx.CommitAsync(true, ct);
        return new(tx.NguoiDung.PhienBanLapLich, Dto(n, [n], now));
    }
    public Task<HocTapResponse<object>> ThayDoiAsync(int chu, int ma, long? version, string action, object input, bool preview, CancellationToken ct) => ChayAsync(chu, ma, version, action, input, preview, ct);
    public async Task<HocTapResponse<AnhHuongNhiemVuResponse>> XemTruocAsync(int chu, int ma, XemThayDoiNhiemVuRequest r, CancellationToken ct)
    {
        object input;
        try
        {
            input = r.ThaoTac switch
            {
                "update" => r.NoiDung.Deserialize<NhiemVuRequest>(Json)!, "children" => r.NoiDung.Deserialize<ThemNhiemVuConRequest>(Json)!,
                "progress" or "complete" or "reopen" => r.NoiDung.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null ? new TienDoNhiemVuRequest() : r.NoiDung.Deserialize<TienDoNhiemVuRequest>(Json)!,
                "parent" => r.NoiDung.Deserialize<ChaNhiemVuRequest>(Json)!, "scope" => r.NoiDung.Deserialize<PhamViNhiemVuRequest>(Json)!,
                "delete" => new TienDoNhiemVuRequest(), _ => throw Invalid("Thao tác không hợp lệ.")
            };
        }
        catch (JsonException) { throw Invalid("Nội dung xem trước không hợp lệ."); }
        if (input is null) throw Invalid("Thiếu nội dung xem trước.");
        var result = await ChayAsync(chu, ma, null, r.ThaoTac, input, true, ct);
        return new(result.PhienBan, (AnhHuongNhiemVuResponse)result.DuLieu);
    }
    public async Task<HocTapResponse<PhanTrangResponse<LichSuNhiemVuResponse>>> LichSuAsync(int chu, DanhSachLichSuRequest q, CancellationToken ct)
    {
        Validate(q); if ((long)(q.Trang - 1) * q.KichThuocTrang > int.MaxValue || (q.Tu.HasValue && q.Den.HasValue && q.Tu >= q.Den)) throw Invalid("Khoảng/trang không hợp lệ.");
        await using var tx = await dieuPhoi.MoAsync(chu, null, false, ct);
        var query = store.TruyVan<LichSuNhiemVu>().Where(x => x.MaNguoiDung == chu);
        if (q.MaNhiemVu.HasValue) query = query.Where(x => x.MaNhiemVu == q.MaNhiemVu);
        if (q.HanhDong.HasValue) query = query.Where(x => x.HanhDong == q.HanhDong);
        if (q.Tu.HasValue) query = query.Where(x => x.NgayThayDoi >= q.Tu);
        if (q.Den.HasValue) query = query.Where(x => x.NgayThayDoi < q.Den);
        var count = await store.DemAsync(query, ct);
        var rows = await store.DanhSachAsync(query.OrderByDescending(x => x.NgayThayDoi).ThenByDescending(x => x.Ma).Skip((q.Trang - 1) * q.KichThuocTrang).Take(q.KichThuocTrang)
            .Select(x => new LichSuNhiemVuResponse(x.Ma,x.MaNhiemVu,x.TieuDeNhiemVu,x.HanhDong,x.NguonThayDoi,x.DuLieuTruoc,x.DuLieuSau,x.NgayThayDoi)), ct);
        return new(tx.NguoiDung.PhienBanLapLich, new(rows,q.Trang,q.KichThuocTrang,count));
    }
    private async Task<HocTapResponse<object>> ChayAsync(int chu, int ma, long? version, string action, object input, bool preview, CancellationToken ct)
    {
        await using var tx = await dieuPhoi.MoAsync(chu, version, !preview, ct); var now = clock.GetUtcNow();
        var nodes = await store.CayAsync(chu, ma, ct); var node = nodes.Single(x => x.Ma == ma);
        if (action == "parent" && ((ChaNhiemVuRequest)input).MaNhiemVuCha is int target)
            nodes = nodes.Concat(await store.CayAsync(chu, target, ct)).DistinctBy(x => x.Ma).ToList();
        var before = nodes.ToDictionary(x => x.Ma, Snapshot);
        var beforeCompleted = nodes.ToDictionary(x => x.Ma, x => x.TrangThai == TrangThaiNhiemVu.Completed);
        var previousParents = nodes.Where(x => x.MaNhiemVuCha.HasValue).Select(x => x.MaNhiemVuCha!.Value).ToHashSet();
        var beforeSchedule = nodes.ToDictionary(x => x.Ma,x => DauVetLapLich(x,nodes));
        var beforeEvents = nodes.ToDictionary(x => x.Ma,x => (x.BatDauSuKien,x.KetThucSuKien));
        var added = new List<NhiemVu>(); var deleted = new List<NhiemVu>(); bool confirm;
        var checklistConverted = new List<int>(); var progressConverted = new List<int>();
        var preserved = new HashSet<NhiemVu>();
        switch (action)
        {
            case "update":
                var update = (NhiemVuRequest)input; KiemTra(update); confirm = update.HuyPhienLienQuan;
                if (update.MaMonHoc != node.MaMonHoc || (update.MaHocKy.HasValue && update.MaHocKy != node.MaHocKy)) throw new HocTapException(409,"TASK_SCOPE_ACTION_REQUIRED","Đổi học kỳ/môn qua thao tác đổi phạm vi của nhiệm vụ gốc.");
                if (nodes.Any(x => x.MaNhiemVuCha == ma) && update.ThoiLuongDuKienPhut.HasValue) throw new HocTapException(409,"TASK_ESTIMATE_IS_DERIVED","Cha lấy thời lượng từ các lá.");
                if (nodes.Any(x => x.MaNhiemVuCha == ma) && update.Checklist is { Length: > 0 })
                    throw new HocTapException(409,"TASK_CHECKLIST_REQUIRES_LEAF","Nhiệm vụ đã chia nhỏ lấy tiến độ từ các bước con. Hãy thêm checklist vào một bước nhỏ.");
                Gan(node,update,(node.MaHocKy,node.MaMonHoc)); GanChecklist(node, update.Checklist, now); break;
            case "children":
                var children = (ThemNhiemVuConRequest)input; Validate(children); confirm = children.HuyPhienLienQuan;
                var retained = ChuanBiChiaNho(node, nodes, added, now);
                if (retained is not null)
                {
                    preserved.Add(retained);
                    (retained.ChecklistJson is not null ? checklistConverted : progressConverted).Add(ma);
                }
                foreach (var r in children.DanhSach)
                {
                    KiemTra(r);
                    if ((r.MaHocKy.HasValue && r.MaHocKy != node.MaHocKy) || (r.MaMonHoc.HasValue && r.MaMonHoc != node.MaMonHoc)) throw Invalid("Con phải cùng học kỳ/môn với cha.");
                    var child = new NhiemVu { Ma = -1 - added.Count, MaNguoiDung = chu, MaNhiemVuCha = ma, NgayTao = now, NgayCapNhat = now };
                    Gan(child,r,(node.MaHocKy,node.MaMonHoc)); GanChecklist(child, r.Checklist, now); added.Add(child); nodes.Add(child);
                }
                break;
            case "progress": case "complete": case "reopen":
                var progress = (TienDoNhiemVuRequest)input; Validate(progress); confirm = progress.HuyPhienLienQuan;
                if (nodes.Any(x => x.MaNhiemVuCha == ma)) throw new HocTapException(409,"TASK_PROGRESS_IS_DERIVED","Tiến độ được tổng hợp từ các bước con. Hãy cập nhật từng bước nhỏ.");
                if (node.ChecklistJson is not null) throw new HocTapException(409,"TASK_PROGRESS_IS_DERIVED","Tiến độ được tính từ checklist của nhiệm vụ.");
                var value = action == "complete" ? 100 : progress.TienDo;
                if (action == "reopen" && value == 100) throw Invalid("Mở lại nhận tiến độ 0–99.");
                GanTienDo(node, value, now); break;
            case "parent":
                var parent = (ChaNhiemVuRequest)input; confirm = parent.HuyPhienLienQuan;
                if (parent.MaNhiemVuCha is int pid)
                {
                    var pn = nodes.Single(x => x.Ma == pid);
                    if (pn.MaHocKy != node.MaHocKy || pn.MaMonHoc != node.MaMonHoc) throw new HocTapException(409,"TASK_SCOPE_CONFLICT","Không chuyển cha khác học kỳ/môn. Đổi phạm vi cả cây trước.");
                    // Kiểm tra liên kết cha-con yêu cầu trước khi tách phần việc cũ của lá để bảo toàn dữ liệu.
                    // Nếu làm ngược thứ tự, liên kết gây vòng có thể bị biến thành nhiệm vụ cùng cấp được sinh tự động.
                    var oldParent = node.MaNhiemVuCha;
                    var moved = oldParent != pid ? Nhanh(nodes, ma).Select(n => n.Ma).ToHashSet() : null;
                    node.MaNhiemVuCha = pid; KiemTraRung(nodes, moved); node.MaNhiemVuCha = oldParent;
                    var retainedParent = ChuanBiChiaNho(pn, nodes, added, now);
                    if (retainedParent is not null)
                    {
                        preserved.Add(retainedParent);
                        (retainedParent.ChecklistJson is not null ? checklistConverted : progressConverted).Add(pid);
                    }
                }
                node.MaNhiemVuCha = parent.MaNhiemVuCha; break;
            case "scope":
                var scopeRequest = (PhamViNhiemVuRequest)input; confirm = scopeRequest.HuyPhienLienQuan;
                if (node.MaNhiemVuCha.HasValue) throw new HocTapException(409,"TASK_ROOT_REQUIRED","Chỉ đổi phạm vi từ nhiệm vụ gốc.");
                var scope = await PhamViAsync(chu,scopeRequest.MaHocKy,scopeRequest.MaMonHoc,ct);
                foreach (var n in nodes) { n.MaHocKy = scope.HocKy; n.MaMonHoc = scope.MonHoc; } break;
            case "trash":
            case "delete":
                confirm = ((TienDoNhiemVuRequest)input).HuyPhienLienQuan; deleted = Nhanh(nodes,ma).ToList(); nodes.RemoveAll(x => deleted.Contains(x)); break;
            default: throw Invalid("Thao tác không hợp lệ.");
        }
        KiemTraRung(nodes, added.Count > 0 ? added.Select(n => n.Ma).ToHashSet() : null);
        QuyTacCay.BoUocLuongCha(nodes);
        foreach (var former in nodes.Where(n => previousParents.Contains(n.Ma) && !nodes.Any(child => child.MaNhiemVuCha == n.Ma)))
            GanTienDo(former, 0, now);
        QuyTacCay.TongHopTienDo(nodes, now);
        var changedSchedule = nodes.Where(x => !beforeSchedule.TryGetValue(x.Ma,out var old) || DauVetLapLich(x,nodes) != old).Select(x => x.Ma).ToArray();
        var changedEvents = nodes.Where(x => !beforeEvents.TryGetValue(x.Ma,out var old) || old != (x.BatDauSuKien,x.KetThucSuKien)).Select(x => x.Ma).ToHashSet();
        var affected = await PhienBiAnhHuongAsync(chu,nodes,deleted,changedSchedule,now,ct,changedEvents);
        var deletedIds = deleted.Select(x => x.Ma).ToArray();
        var changedIds = nodes.Where(x => x.Ma > 0 && before.TryGetValue(x.Ma,out var old) && Snapshot(x) != old).Select(x => x.Ma).ToArray();
        var impact = new AnhHuongNhiemVuResponse(deleted.Count,
            0, // Giữ trường phản hồi cũ để tương thích; hàng đợi nhắc hạn đã được gỡ.
            await store.DemAsync(store.TruyVan<ThongBao>().Where(x => x.MaNguoiDung == chu && deletedIds.Contains(x.MaNhiemVu)),ct),
            await store.DemAsync(store.TruyVan<TepDinhKemNhiemVu>().Where(x => x.MaNguoiTaiLen == chu && deletedIds.Contains(x.MaNhiemVu)),ct),
            affected.Select(x => x.Ma).ToArray(),
            await store.DanhSachAsync(store.TruyVan<PhienTuHoc>().Where(x => x.MaNguoiDung == chu && deletedIds.Contains(x.MaNhiemVu)).Select(x => x.Ma),ct), changedIds)
        {
            MaNhiemVuMoLai = action is "children" or "parent"
                ? nodes.Where(n => beforeCompleted.GetValueOrDefault(n.Ma) && n.TienDo < 100).Select(n => n.Ma).ToArray() : [],
            MaChecklistChuyenThanhBuoc = checklistConverted,
            MaTienDoChuyenThanhBuoc = progressConverted,
        };
        if (preview) return new(tx.NguoiDung.PhienBanLapLich, impact);
        var structureConfirmed = input switch { ThemNhiemVuConRequest r => r.XacNhanDoiCauTruc, ChaNhiemVuRequest r => r.XacNhanDoiCauTruc, _ => true };
        if (!structureConfirmed && (impact.MaNhiemVuMoLai.Count > 0 || checklistConverted.Count > 0 || progressConverted.Count > 0))
            throw new HocTapException(409,"TASK_STRUCTURE_CONFIRMATION_REQUIRED","Thay đổi sẽ mở lại nhiệm vụ hoặc chuyển phần việc hiện có thành bước nhỏ. Hãy xem trước và xác nhận.",new { anhHuong = impact });
        if (affected.Count > 0 && !confirm) throw new HocTapException(409,"SCHEDULE_CHANGE_CONFIRMATION_REQUIRED","Thao tác cần hủy các phiên dự kiến liên quan. Hãy xem trước và xác nhận.",new { anhHuong = impact });
        await XuLyPhienAsync(affected,confirm,false,now,ct);
        if (action == "trash")
        {
            await DungLichCuaNhiemVuTrongThungRacAsync(chu, deletedIds, now, ct);
            node.MaChaTruocKhiXoa = node.MaNhiemVuCha;
            node.MaNhiemVuCha = null;
        }
        foreach (var n in added) { n.Ma = 0; store.Them(n); }
        foreach (var n in nodes.Where(x => x.Ma > 0 && changedIds.Contains(x.Ma))) n.NgayCapNhat = now;
        foreach (var n in deleted)
        {
            if (action == "trash")
            {
                n.NgayXoa = now;
                n.MaNhomXoa = ma;
                GhiLichSu(n, before[n.Ma], null, HanhDongLichSuNhiemVu.Trashed, "User", now);
            }
            else
            {
                GhiLichSu(n,before[n.Ma],null,HanhDongLichSuNhiemVu.Deleted,"User",now);
                store.Xoa(n);
            }
        }
        await store.LuuAsync(ct);
        foreach (var n in added) GhiLichSu(n,null,Snapshot(n),HanhDongLichSuNhiemVu.Created,preserved.Contains(n) ? "System" : "User",now);
        // Ghi thao tác thêm bước ở cha ngay cả khi phần trăm không đổi. Bỏ bước tự sinh giữ tiến độ khỏi tên hiển thị.
        var buocDaThem = action == "children" ? added.Where(n => !preserved.Contains(n)).Select(n => n.TieuDe).ToArray() : [];
        foreach (var n in nodes.Where(x => changedIds.Contains(x.Ma) || (x.Ma == ma && buocDaThem.Length > 0)))
        {
            var old = before[n.Ma];
            var after = Snapshot(n, n.Ma == ma && buocDaThem.Length > 0 ? buocDaThem : null);
            var isCompleted = n.TrangThai == TrangThaiNhiemVu.Completed;
            var changedCompletion = beforeCompleted[n.Ma] != isCompleted;
            var historyAction = changedCompletion && isCompleted ? HanhDongLichSuNhiemVu.Completed
                : changedCompletion && !isCompleted ? HanhDongLichSuNhiemVu.Reopened
                : HanhDongLichSuNhiemVu.Updated;
            GhiLichSu(n,old,after,historyAction,n.Ma == ma ? "User" : "System",now);
        }
        var changed = changedIds.Length > 0 || added.Count > 0 || deleted.Count > 0 || affected.Count > 0;
        await tx.CommitAsync(changed,ct);
        object data = action is "delete" or "trash" ? impact : action == "children" ? added.Select(x => Dto(x,nodes,now)).ToArray() : Dto(node,nodes,now);
        return new(tx.NguoiDung.PhienBanLapLich,data);
    }

    public async Task<HocTapResponse<PhanTrangResponse<NhiemVuTrongThungRacResponse>>> ThungRacAsync(int chu, int trang, CancellationToken ct)
    {
        const int pageSize = 20;
        if (trang < 1 || (long)(trang - 1) * pageSize > int.MaxValue) throw Invalid("Trang không hợp lệ.");
        await using var tx = await dieuPhoi.MoAsync(chu, null, false, ct);
        var deleted = store.NhiemVuTrongThungRac().Where(n => n.MaNguoiDung == chu);
        var roots = deleted.Where(n => n.Ma == n.MaNhomXoa);
        var count = await store.DemAsync(roots, ct);
        var items = await store.DanhSachAsync(roots.OrderByDescending(n => n.NgayXoa).ThenByDescending(n => n.Ma)
            .Skip((trang - 1) * pageSize).Take(pageSize)
            .Select(n => new NhiemVuTrongThungRacResponse(n.Ma, n.TieuDe, n.MoTa, n.NgayXoa!.Value, n.HanHoanThanh,
                deleted.Count(child => child.MaNhomXoa == n.Ma))), ct);
        await tx.CommitAsync(false, ct);
        return new(tx.NguoiDung.PhienBanLapLich, new(items, trang, pageSize, count));
    }

    public async Task<long> XuLyThungRacAsync(int chu, int ma, long version, bool xoaVinhVien, CancellationToken ct)
    {
        await using var tx = await dieuPhoi.MoAsync(chu, version, true, ct);
        var now = clock.GetUtcNow();
        var group = await store.DanhSachAsync(store.NhiemVuTrongThungRac().Where(n => n.MaNguoiDung == chu && n.MaNhomXoa == ma), ct);
        var root = group.SingleOrDefault(n => n.Ma == ma) ?? throw NotFound();
        if (xoaVinhVien)
        {
            foreach (var task in group)
            {
                GhiLichSu(task, Snapshot(task), null, HanhDongLichSuNhiemVu.Deleted, "User", now);
                store.Xoa(task);
            }
        }
        else
        {
            var before = group.ToDictionary(n => n.Ma, Snapshot);
            var existing = new List<NhiemVu>();
            if (root.MaChaTruocKhiXoa is int parentId &&
                await store.DauTienAsync(store.TruyVan<NhiemVu>().Where(n => n.Ma == parentId && n.MaNguoiDung == chu), ct) is not null)
            {
                existing = await store.CayAsync(chu, parentId, ct);
                root.MaNhiemVuCha = parentId;
                try { KiemTraRung([.. existing, .. group], group.Select(n => n.Ma).ToHashSet()); }
                catch (HocTapException e) when (e.Code is "TASK_SCOPE_CONFLICT" or "TASK_TREE_LIMIT" or "TASK_DEPTH_LIMIT" or "TASK_DEADLINE_CONFLICT")
                {
                    root.MaNhiemVuCha = null;
                    existing.Clear();
                }
            }
            var beforeExisting = existing.ToDictionary(n => n.Ma, Snapshot);
            var preserved = new List<NhiemVu>();
            if (root.MaNhiemVuCha is int restoreParent && existing.SingleOrDefault(n => n.Ma == restoreParent) is { } parent)
                ChuanBiChiaNho(parent, existing, preserved, now);
            List<NhiemVu> tree = [.. existing, .. group];
            KiemTraRung(tree);
            QuyTacCay.BoUocLuongCha(tree);
            QuyTacCay.TongHopTienDo(tree, now);
            var changed = existing.Where(n => beforeExisting.ContainsKey(n.Ma) && (beforeExisting[n.Ma] != Snapshot(n) || n.Ma == root.MaNhiemVuCha)).ToList();
            var events = group.Where(n => n.BatDauSuKien.HasValue).Select(n => n.Ma).ToHashSet();
            var affected = await PhienBiAnhHuongAsync(chu, tree, [], changed.Select(n => n.Ma).ToArray(), now, ct, events);
            if (affected.Count > 0)
                throw new HocTapException(409, "RESTORE_SCHEDULE_CONFLICT", "Khôi phục sẽ ảnh hưởng phiên tự học đã lên lịch. Hãy điều chỉnh phiên liên quan rồi thử lại.");
            foreach (var task in preserved) { task.Ma = 0; store.Them(task); }
            await store.LuuAsync(ct);
            foreach (var task in preserved) GhiLichSu(task, null, Snapshot(task), HanhDongLichSuNhiemVu.Created, "System", now);
            foreach (var task in group)
            {
                task.NgayXoa = null;
                task.MaNhomXoa = null;
                task.MaChaTruocKhiXoa = null;
                task.NgayCapNhat = now;
                GhiLichSu(task, before[task.Ma], Snapshot(task), HanhDongLichSuNhiemVu.Restored, "User", now);
            }
            foreach (var task in changed.Where(n => beforeExisting.ContainsKey(n.Ma) && beforeExisting[n.Ma] != Snapshot(n)))
            {
                task.NgayCapNhat = now;
                GhiLichSu(task, beforeExisting[task.Ma], Snapshot(task), HanhDongLichSuNhiemVu.Updated, "System", now);
            }
        }
        await tx.CommitAsync(true, ct);
        return tx.NguoiDung.PhienBanLapLich;
    }

    private async Task DungLichCuaNhiemVuTrongThungRacAsync(int chu, int[] ids, DateTimeOffset now, CancellationToken ct)
    {
        var sessions = await store.DanhSachAsync(store.TruyVan<PhienTuHoc>().Where(x =>
            x.MaNguoiDung == chu && ids.Contains(x.MaNhiemVu) && x.TrangThai == TrangThaiPhienTuHoc.Planned), ct);
        foreach (var session in sessions) { session.TrangThai = TrangThaiPhienTuHoc.Cancelled; session.NgayCapNhat = now; }
        var notifications = await store.DanhSachAsync(store.TruyVan<ThongBao>().Where(x =>
            x.MaNguoiDung == chu && ids.Contains(x.MaNhiemVu) && (x.TrangThaiPhat == TrangThaiPhatThongBao.Pending || x.TrangThaiPhat == TrangThaiPhatThongBao.Failed)), ct);
        foreach (var notification in notifications)
        {
            notification.TrangThaiPhat = TrangThaiPhatThongBao.Cancelled;
            notification.NgayPhat = notification.LanThuTiepTheoLuc = null;
            notification.NgayCapNhat = now;
        }
    }
    private async Task<List<PhienTuHoc>> PhienBiAnhHuongAsync(int chu, IReadOnlyList<NhiemVu> nodes, IReadOnlyList<NhiemVu> deleted, IReadOnlyList<int> relevant, DateTimeOffset now, CancellationToken ct, IReadOnlySet<int>? changedEvents = null)
    {
        if (relevant.Count == 0 && deleted.Count == 0 && (changedEvents is null || changedEvents.Count == 0)) return [];
        var ids = relevant.Concat(deleted.Select(x => x.Ma)).Where(x => x > 0).ToArray();
        if (await store.DemAsync(store.TruyVan<KhoangThoiGianHoc>().Where(x => x.MaNguoiDung == chu && ids.Contains(x.MaNhiemVu) && x.KetThucThucTe == null),ct) > 0)
            throw new HocTapException(409,"SESSION_IN_PROGRESS","Hãy kết thúc đoạn thực học trước khi thay đổi nhiệm vụ.");
        var sessions = await store.DanhSachAsync(store.TruyVan<PhienTuHoc>().Where(x => x.MaNguoiDung == chu && (x.TrangThai == TrangThaiPhienTuHoc.InProgress || (x.TrangThai == TrangThaiPhienTuHoc.Planned && x.KetThucDuKien > now))).Take(10001),ct);
        if (sessions.Count > 10000) throw Invalid("Quá nhiều phiên để kiểm tra; hãy thu hẹp dữ liệu.");
        var map = nodes.ToDictionary(x => x.Ma); var removed = deleted.Select(x => x.Ma).ToHashSet(); var cancel = new HashSet<PhienTuHoc>();
        foreach (var s in sessions)
        {
            var invalid = removed.Contains(s.MaNhiemVu);
            if (relevant.Contains(s.MaNhiemVu) && map.TryGetValue(s.MaNhiemVu,out var n)) invalid |= n.TienDo == 100 || !n.ThoiLuongDuKienPhut.HasValue || nodes.Any(x => x.MaNhiemVuCha == n.Ma) || (QuyTacCay.HanHieuLuc(n,map).Han is DateTimeOffset due && s.KetThucDuKien > due);
            invalid |= nodes.Any(x => changedEvents is not null && changedEvents.Contains(x.Ma) && x.BatDauSuKien is DateTimeOffset start && x.KetThucSuKien is DateTimeOffset end && start < s.KetThucDuKien && s.BatDauDuKien < end);
            if (invalid)
            {
                if (s.TrangThai == TrangThaiPhienTuHoc.InProgress) throw new HocTapException(409,"SESSION_IN_PROGRESS","Thay đổi ảnh hưởng phiên đang học; hãy kết thúc phiên trước.");
                cancel.Add(s);
            }
        }
        foreach (var n in nodes.Where(x => relevant.Contains(x.Ma) && !nodes.Any(c => c.MaNhiemVuCha == x.Ma) && x.ThoiLuongConLaiPhut.HasValue))
        {
            var pending = sessions.Where(s => s.MaNhiemVu == n.Ma && !cancel.Contains(s)).OrderByDescending(s => s.BatDauDuKien).ToList();
            var booked = pending.Sum(s => (s.KetThucDuKien - (s.BatDauDuKien > now ? s.BatDauDuKien : now)).TotalMinutes);
            foreach (var s in pending)
            {
                if (booked <= n.ThoiLuongConLaiPhut!.Value) break;
                if (s.TrangThai == TrangThaiPhienTuHoc.InProgress) throw new HocTapException(409,"SESSION_IN_PROGRESS","Tiến độ mới làm thừa phiên đang học; hãy kết thúc phiên trước.");
                cancel.Add(s); booked -= (s.KetThucDuKien - (s.BatDauDuKien > now ? s.BatDauDuKien : now)).TotalMinutes;
            }
        }
        return cancel.OrderBy(x => x.Ma).ToList();
    }
    private static Task XuLyPhienAsync(List<PhienTuHoc> sessions,bool confirm,bool preview,DateTimeOffset now,CancellationToken ct)
    {
        if (sessions.Count > 0 && !confirm && !preview) throw new HocTapException(409,"SCHEDULE_CHANGE_CONFIRMATION_REQUIRED","Cần xác nhận hủy phiên dự kiến bị ảnh hưởng.",new { maPhienBiHuy = sessions.Select(x => x.Ma).ToArray() });
        if (!preview) foreach (var s in sessions) { s.TrangThai = TrangThaiPhienTuHoc.Cancelled; s.NgayCapNhat = now; }
        return Task.CompletedTask;
    }
    private async Task<(int? HocKy,int? MonHoc)> PhamViAsync(int chu,int? hocKy,int? mon,CancellationToken ct)
    {
        if (hocKy is <= 0 || mon is <= 0) throw Invalid("Mã học kỳ/môn phải lớn hơn 0.");
        if (mon.HasValue)
        {
            var course = await store.DauTienAsync(store.TruyVan<MonHoc>().Where(x => x.Ma == mon && x.HocKy.MaNguoiDung == chu),ct) ?? throw NotFound();
            if (hocKy.HasValue && hocKy != course.MaHocKy) throw Invalid("Môn không thuộc học kỳ đã chọn."); hocKy = course.MaHocKy;
        }
        if (hocKy.HasValue && await store.DemAsync(store.TruyVan<HocKy>().Where(x => x.Ma == hocKy && x.MaNguoiDung == chu),ct) == 0) throw NotFound();
        return (hocKy,mon);
    }
    private static void Gan(NhiemVu n,NhiemVuRequest r,(int? HocKy,int? MonHoc) scope)
    {
        n.TieuDe = r.TieuDe.Trim(); n.MoTa = string.IsNullOrWhiteSpace(r.MoTa) ? null : r.MoTa.Trim();
        n.MaHocKy = scope.HocKy; n.MaMonHoc = scope.MonHoc; n.Loai = r.Loai ?? (scope.MonHoc.HasValue ? LoaiNhiemVu.Assignment : LoaiNhiemVu.Personal);
        n.MucDoUuTien = r.MucDoUuTien; n.HanHoanThanh = r.HanHoanThanh?.ToUniversalTime(); n.BatDauSuKien = r.BatDauSuKien?.ToUniversalTime(); n.KetThucSuKien = r.KetThucSuKien?.ToUniversalTime();
        n.ThoiLuongDuKienPhut = r.ThoiLuongDuKienPhut; n.NhacTruocGio = r.NhacTruocGio;
        if (r.MocNhacTruocPhut is { } offsets)
        {
            if (offsets.Any(x => x is < 0 or > 525600))
                throw Invalid("Mỗi mốc nhắc phải nằm trong khoảng 0 đến 525.600 phút.");
            n.MocNhacTruocPhut = offsets.Length == 0 ? null : offsets.Distinct().OrderDescending().ToArray();
        }
    }
    private static void KiemTra(NhiemVuRequest r)
    {
        Validate(r);
        if (string.IsNullOrWhiteSpace(r.TieuDe) || !Enum.IsDefined(r.MucDoUuTien) || (r.Loai.HasValue && !Enum.IsDefined(r.Loai.Value))) throw Invalid("Tiêu đề/loại/ưu tiên không hợp lệ.");
        if (r.BatDauSuKien.HasValue != r.KetThucSuKien.HasValue || (r.BatDauSuKien.HasValue && r.KetThucSuKien <= r.BatDauSuKien)) throw Invalid("Giờ sự kiện cần đủ hai đầu và kết thúc sau bắt đầu.");
    }
    private static MucChecklist[] DocChecklist(NhiemVu task) => task.ChecklistJson is { } json
        ? JsonSerializer.Deserialize<MucChecklist[]>(json, Json) ?? [] : [];

    private static NhiemVu? ChuanBiChiaNho(NhiemVu parent, List<NhiemVu> nodes, List<NhiemVu> added, DateTimeOffset now)
    {
        if (nodes.Any(n => n.MaNhiemVuCha == parent.Ma)) return null;
        var checklist = DocChecklist(parent);
        if (checklist.Length == 0 && parent.TienDo == 0) return null;
        var retained = new NhiemVu
        {
            Ma = -1 - added.Count, MaNguoiDung = parent.MaNguoiDung, MaNhiemVuCha = parent.Ma,
            MaHocKy = parent.MaHocKy, MaMonHoc = parent.MaMonHoc, Loai = parent.Loai, MucDoUuTien = parent.MucDoUuTien,
            TieuDe = checklist.Length > 0 ? "Công việc chung" : "Nhiệm vụ đã bắt đầu",
            ChecklistJson = checklist.Length > 0 ? parent.ChecklistJson : null,
            ThoiLuongDuKienPhut = parent.ThoiLuongDuKienPhut,
            NgayTao = now, NgayCapNhat = now, NgayHoanThanh = parent.NgayHoanThanh,
        };
        GanTienDo(retained, checklist.Length > 0 ? checklist.Count(item => item.DaXong) * 100 / checklist.Length : parent.TienDo, now);
        parent.ChecklistJson = null;
        added.Add(retained); nodes.Add(retained);
        return retained;
    }

    private static void GanChecklist(NhiemVu task, MucChecklist[]? items, DateTimeOffset now)
    {
        if (items is null) return;
        if (items.Any(item => item is null || string.IsNullOrWhiteSpace(item.TieuDe) || item.TieuDe.Trim().Length > 200))
            throw Invalid("Mỗi mục checklist cần tiêu đề từ 1 đến 200 ký tự.");
        if (items.Length == 0) { task.ChecklistJson = null; return; }
        var normalized = items.Select(item => item with { TieuDe = item.TieuDe.Trim() }).ToArray();
        if (!normalized.SequenceEqual(DocChecklist(task))) task.ChecklistJson = JsonSerializer.Serialize(normalized, Json);
        GanTienDo(task, normalized.Count(item => item.DaXong) * 100 / normalized.Length, now);
    }

    private static void GanTienDo(NhiemVu task, int value, DateTimeOffset now)
    {
        QuyTacCay.GanTienDo(task, value, now);
    }
    private static void Validate(object r)
    {
        var errors = new List<ValidationResult>(); if (!Validator.TryValidateObject(r,new ValidationContext(r),errors,true)) throw Invalid(string.Join(" ",errors.Select(x => x.ErrorMessage)));
    }
    private static void KiemTraRung(List<NhiemVu> nodes, IReadOnlySet<int>? nhiemVuDoiDoSau = null)
    {
        var map = nodes.ToDictionary(x => x.Ma); var groups = new Dictionary<int,List<NhiemVu>>();
        foreach (var n in nodes)
        {
            var current = n; var seen = new HashSet<int>();
            while (current.MaNhiemVuCha is int id)
            {
                if (!seen.Add(current.Ma)) throw new HocTapException(409,"TASK_CYCLE","Không được tạo vòng trong cây.");
                if (!map.TryGetValue(id,out var p)) throw new HocTapException(409,"TASK_TREE_INVALID","Thiếu nhiệm vụ cha."); current = p;
            }
            if (!groups.TryGetValue(current.Ma,out var group)) groups[current.Ma] = group = []; group.Add(n);
        }
        foreach (var group in groups.Values) QuyTacCay.KiemTra(group, nhiemVuDoiDoSau);
    }
    private static IReadOnlyList<NhiemVu> Nhanh(IReadOnlyList<NhiemVu> nodes,int id)
    {
        var children = nodes.ToLookup(x => x.MaNhiemVuCha); var result = new List<NhiemVu>();
        void Visit(NhiemVu n) { result.Add(n); foreach (var c in children[n.Ma]) Visit(c); }
        Visit(nodes.Single(x => x.Ma == id)); return result;
    }
    private static NhiemVuResponse Dto(NhiemVu n,IReadOnlyList<NhiemVu> tree,DateTimeOffset now)
    {
        var map = tree.ToDictionary(x => x.Ma); var han = QuyTacCay.HanHieuLuc(n,map); var branch = Nhanh(tree,n.Ma);
        var leaves = branch.Where(x => !tree.Any(c => c.MaNhiemVuCha == x.Ma)).ToArray(); var missing = leaves.Any(x => !x.ThoiLuongDuKienPhut.HasValue);
        var estimate = missing ? (int?)null : checked(leaves.Sum(x => x.ThoiLuongDuKienPhut!.Value));
        var remaining = missing ? (int?)null : checked(leaves.Sum(x => x.ThoiLuongConLaiPhut!.Value));
        var ancestors = new List<NhiemVuChaTomTat>();
        var node = n;
        while (node.MaNhiemVuCha is int parentId && map.TryGetValue(parentId, out var parent))
        {
            ancestors.Add(new(parent.Ma, parent.TieuDe, parent.HanHoanThanh));
            node = parent;
        }
        ancestors.Reverse();
        return new(n.Ma,n.MaHocKy,n.MaMonHoc,n.MaNhiemVuCha,n.TieuDe,n.MoTa,n.Loai,n.MucDoUuTien,n.HanHoanThanh,han.Han,han.Nguon,n.BatDauSuKien,n.KetThucSuKien,n.TrangThai,n.TienDo,estimate,remaining,missing,branch.Count>1,n.TienDo<100 && han.Han.HasValue && han.Han<now,n.NhacTruocGio,n.NgayHoanThanh,n.NgayTao,n.NgayCapNhat)
        {
            DaGhim = n.DaGhim,
            MocNhacTruocPhut = n.MocNhacTruocPhut,
            Checklist = DocChecklist(n),
            TieuDeNhiemVuCha = n.MaNhiemVuCha is int maCha ? map.GetValueOrDefault(maCha)?.TieuDe : null,
            DuongDanNhiemVuCha = ancestors,
        };
    }
    private static string Snapshot(NhiemVu n) => Snapshot(n, null);
    private static string Snapshot(NhiemVu n, string[]? buocDaThem)
    {
        var snapshot = new { n.TieuDe,n.MoTa,Checklist = DocChecklist(n),n.MaNhiemVuCha,n.MaHocKy,n.MaMonHoc,n.Loai,n.MucDoUuTien,n.HanHoanThanh,n.BatDauSuKien,n.KetThucSuKien,n.TienDo,n.TrangThai,n.ThoiLuongDuKienPhut,n.NhacTruocGio,n.MocNhacTruocPhut,n.NgayHoanThanh };
        if (buocDaThem is null) return JsonSerializer.Serialize(snapshot, Json);
        var chiTiet = JsonSerializer.SerializeToNode(snapshot, Json)!.AsObject();
        chiTiet["loaiHoatDong"] = "StepsAdded";
        chiTiet["cacBuocDaThem"] = JsonSerializer.SerializeToNode(buocDaThem, Json);
        return chiTiet.ToJsonString(Json);
    }
    private static string DauVetLapLich(NhiemVu n,IReadOnlyList<NhiemVu> nodes) => JsonSerializer.Serialize(new
    {
        n.MaNhiemVuCha,n.MaHocKy,n.MaMonHoc,n.TienDo,n.ThoiLuongDuKienPhut,n.BatDauSuKien,n.KetThucSuKien,
        Han=QuyTacCay.HanHieuLuc(n,nodes.ToDictionary(x=>x.Ma)).Han,CoCon=nodes.Any(x=>x.MaNhiemVuCha==n.Ma)
    },Json);
    private void GhiLichSu(NhiemVu n,string? before,string? after,HanhDongLichSuNhiemVu action,string source,DateTimeOffset now) => store.Them(new LichSuNhiemVu { MaNguoiDung=n.MaNguoiDung,MaNhiemVu=n.Ma,TieuDeNhiemVu=n.TieuDe,HanhDong=action,NguonThayDoi=source,DuLieuTruoc=before,DuLieuSau=after,NgayThayDoi=now });
    private static HocTapException Invalid(string message) => new(400,"VALIDATION_ERROR",message);
    private static HocTapException NotFound() => new(404,"RESOURCE_NOT_FOUND","Không tìm thấy dữ liệu.");
}
