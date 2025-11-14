using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmpTech.Camera.Data.Configurations;

public class PageVisitCfg : BaseEntityTypeConfiguration<PageVisit>
{
    public override void Configure(EntityTypeBuilder<PageVisit> builder)
    {
        builder.Property(r => r.PageName).HasMaxLength(50).IsRequired().HasComment("页面名称");
        builder.Property(r => r.EnterTime).IsRequired().HasComment("进入时间");
        builder.Property(r => r.LeaveTime).IsRequired().HasComment("离开时间");
        builder.Property(r => r.Duration).IsRequired().HasComment("持续时长");
        builder.Property(r => r.FlowId).IsRequired().HasComment("流程ID");

        builder.HasOne(r => r.BusinessFlow)
            .WithMany(b => b.PageVisits)
            .HasForeignKey(r => r.FlowId)
            .OnDelete(DeleteBehavior.Cascade);

        base.Configure(builder);
    }
}