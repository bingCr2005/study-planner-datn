using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyPlanner.Domain.Entities;

namespace StudyPlanner.Infrastructure.Data.Configurations;

public sealed class LichNhacConfiguration : IEntityTypeConfiguration<LichNhac>
{
    public void Configure(EntityTypeBuilder<LichNhac> builder)
    {
        builder.ToTable("lich_nhac", t => t.HasCheckConstraint(
            "CK_lich_nhac_nhac_truoc_phut", "nhac_truoc_phut BETWEEN 0 AND 525600"));
        builder.HasKey(x => x.Ma);
        builder.Property(x => x.Ma).HasColumnName("ma").UseIdentityByDefaultColumn();
        builder.Property(x => x.MaNhiemVu).HasColumnName("ma_nhiem_vu");
        builder.Property(x => x.NhacTruocPhut).HasColumnName("nhac_truoc_phut");
        builder.Property(x => x.ThoiDiemNhac).HasColumnName("thoi_diem_nhac");
        builder.Property(x => x.NgayHuy).HasColumnName("ngay_huy");
        builder.HasIndex(x => new { x.MaNhiemVu, x.NhacTruocPhut, x.ThoiDiemNhac }).IsUnique();
        builder.HasOne(x => x.NhiemVu).WithMany().HasForeignKey(x => x.MaNhiemVu).OnDelete(DeleteBehavior.Cascade);
    }
}
