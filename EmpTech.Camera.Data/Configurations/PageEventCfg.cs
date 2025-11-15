using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmpTech.Camera.Data.Configurations;

public class PageEventCfg : BaseEntityTypeConfiguration<PageEvent>
{
    public override void Configure(EntityTypeBuilder<PageEvent> builder)
    {
        builder.Property(r => r.EventName).HasMaxLength(50).IsRequired().HasComment("事件名称");
        builder.Property(r => r.EventStartTime).IsRequired().HasComment("开始时间");
        builder.Property(r => r.EventEndTime).IsRequired().HasComment("结束时间");
        builder.Property(r => r.EventState).IsRequired().HasComment("事件状态");
        builder.Property(r => r.Duration).IsRequired().HasComment("事件时长");
        builder.Property(r => r.PageId).IsRequired().HasComment("页面ID");
        builder.Property(r => r.ErrorCode).IsRequired(false).HasMaxLength(50).HasComment("错误码");
        builder.Property(r => r.ErrorMessage).IsRequired(false).HasColumnType("TEXT").HasComment("错误信息");
        
        builder.HasOne(r => r.PageVisit)
            .WithMany(r => r.PageEvents)
            .HasForeignKey(r => r.PageId)
            .OnDelete(DeleteBehavior.Cascade);

        base.Configure(builder);
    }
}