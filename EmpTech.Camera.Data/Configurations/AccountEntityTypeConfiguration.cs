using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Enities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmpTech.Camera.Data.Configurations
{
    public class AccountEntityTypeConfiguration : BaseEntityTypeConfiguration<Account>
    {
        public override void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.Property(r => r.UserName)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("用户名");

            builder.Property(r => r.Description)
                .IsRequired(false)
                .HasMaxLength(500)
                .HasComment("用户描述");

            builder.Property(r => r.PassWord)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("密码");

            base.Configure(builder);
        }
    }
}