using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmpTech.Camera.Data.Configurations;

public class BusinessNoRecordCfg : BaseEntityTypeConfiguration<BusinessNoRecord>
{
    public override void Configure(EntityTypeBuilder<BusinessNoRecord> builder)
    {
        builder.Property(r => r.Key)
            .IsRequired()
            .HasMaxLength(50)
            .HasComment("关键字,可以是日期yyyyMMdd格式或者是证件号码");

        builder.Property(r => r.Value)
            .IsRequired()
            .HasMaxLength(50)
            .HasComment("自增序列号");
        base.Configure(builder);
    }
}