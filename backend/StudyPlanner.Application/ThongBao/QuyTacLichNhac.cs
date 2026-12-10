using StudyPlanner.Application.HocTap;
using StudyPlanner.Domain.Entities;
using StudyPlanner.Domain.Enums;

namespace StudyPlanner.Application.CanhBao;

public static class QuyTacLichNhac
{
    public static readonly TimeSpan DoTreKiemTra = TimeSpan.FromMinutes(2);

    public static IReadOnlyList<LichNhac> DongBo(IReadOnlyList<NhiemVu> tasks,
        IReadOnlyList<LichNhac> schedules, DateTimeOffset now)
    {
        var nodes = tasks.ToDictionary(task => task.Ma);
        var parentIds = tasks.Select(task => task.MaNhiemVuCha).ToHashSet();
        var existing = schedules.ToDictionary(row => (row.MaNhiemVu, row.NhacTruocPhut, row.ThoiDiemNhac));
        var active = new HashSet<LichNhac>();
        var added = new List<LichNhac>();

        foreach (var task in tasks)
        {
            if (task.MocNhacTruocPhut is not { Length: > 0 } offsets ||
                task.TienDo == 100 || task.TrangThai == TrangThaiNhiemVu.Completed || parentIds.Contains(task.Ma) ||
                QuyTacCay.HanHieuLuc(task, nodes).Han is not { } due || due < now - DoTreKiemTra)
                continue;

            foreach (var offset in offsets)
            {
                if (due < now && offset != 0) continue;
                var time = due.AddMinutes(-offset);
                if (!existing.TryGetValue((task.Ma, offset, time), out var row))
                {
                    row = new LichNhac { MaNhiemVu = task.Ma, NhacTruocPhut = offset, ThoiDiemNhac = time };
                    added.Add(row);
                }

                active.Add(row);
                row.NgayHuy = null;
                if (row.ThongBao is null && time <= now)
                {
                    row.ThongBao = new Domain.Entities.ThongBao
                    {
                        MaNguoiDung = task.MaNguoiDung,
                        MaNhiemVu = task.Ma,
                        TieuDe = QuyTacThongBao.SapHan,
                        NoiDung = "Nhiệm vụ sắp đến hạn hoàn thành.",
                        ThoiDiemNhac = time,
                        TrangThaiPhat = TrangThaiPhatThongBao.Delivered,
                        NgayTao = now,
                        NgayPhat = now,
                        NgayCapNhat = now,
                    };
                }
            }
        }

        foreach (var row in schedules)
            if (row.ThongBao is null && !active.Contains(row))
                row.NgayHuy ??= now;

        return added;
    }
}
