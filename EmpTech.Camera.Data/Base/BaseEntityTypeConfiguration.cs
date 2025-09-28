using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmpTech.Camera.Data.Base
{
    /// <summary>
    /// 基础对象的配置
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public abstract class BaseEntityTypeConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
        where TEntity : BaseEntity
    {
        /// <inheritdoc/>
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                .ValueGeneratedOnAdd()
                .HasComment("系统设置表唯一识别ID");

            builder.Property(r => r.InvalidState)
                .IsRequired()
                .HasComment("失效状态，ture：已失效，false 未失效");

            builder.Property(r => r.CreateTime)
                .IsRequired()
                .HasComment("创建时间");
        }
    }
}