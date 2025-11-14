using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmpTech.Camera.Data.Configurations;

public class TakePhotoRecordCfg : BaseEntityTypeConfiguration<TakePhotoRecord>
{
    public override void Configure(EntityTypeBuilder<TakePhotoRecord> builder)
    {
        builder.Property(r => r.DocumentNo)
            .IsRequired()
            .HasMaxLength(50)
            .HasComment("证件号码");
        base.Configure(builder);
    }
}