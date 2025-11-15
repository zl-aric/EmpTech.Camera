using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmpTech.Camera.Data.Configurations;

public class BusinessFlowCfg : BaseEntityTypeConfiguration<BusinessFlow>
{
    public override void Configure(EntityTypeBuilder<BusinessFlow> builder)
    {
        builder.Property(r => r.AuthType).IsRequired().HasComment("认证方式");
        builder.Property(r => r.BusinessType).IsRequired().HasComment("业务类型");
        builder.Property(r => r.StartTime).IsRequired().HasComment("开始时间");
        builder.Property(r => r.EndTime).IsRequired().HasComment("结束时间");
        builder.Property(r => r.Duration).IsRequired().HasComment("持续时长");
        builder.Property(r => r.FlowState).IsRequired().HasComment("流程状态");
        builder.Property(r => r.ErrorCode).IsRequired(false).HasMaxLength(50).HasComment("错误码");
        builder.Property(r => r.ErrorMessage).IsRequired(false).HasColumnType("TEXT").HasComment("错误信息");
        base.Configure(builder);
    }
}