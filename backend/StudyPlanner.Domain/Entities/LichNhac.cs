namespace StudyPlanner.Domain.Entities;

public sealed class LichNhac
{
    public int Ma { get; set; }
    public int MaNhiemVu { get; set; }
    public NhiemVu NhiemVu { get; set; } = null!;
    public int NhacTruocPhut { get; set; }
    public DateTimeOffset ThoiDiemNhac { get; set; }
    public DateTimeOffset? NgayHuy { get; set; }
    public ThongBao? ThongBao { get; set; }
}
