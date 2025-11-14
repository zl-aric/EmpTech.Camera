using EmpTech.Camera.Data.Base;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using EmpTech.Camera.Data.Entities;

namespace EmpTech.Camera.Data
{
    /// <summary>
    /// 数据库 上下文
    /// </summary>
    /// <param name="options"></param>
    public class EmpTechDbContext(DbContextOptions<EmpTechDbContext> options) : DbContext(options)
    {
        public DbSet<TakePhotoRecord> TakePhotoRecords { get; set; }

        public DbSet<BusinessNoRecord> BusinessNoRecords { get; set; }

        public DbSet<BusinessFlow> BusinessFlows { get; set; }

        public DbSet<PageVisit> PageVisits { get; set; }

        public DbSet<PageEvent> PageEvents { get; set; }

        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //配置Entity的Configuration
            ApplyConfiguration(modelBuilder);
            base.OnModelCreating(modelBuilder);
        }

        private void ApplyConfiguration(ModelBuilder modelBuilder)
        {
            var assembly = Assembly.GetAssembly(typeof(BaseEntityTypeConfiguration<>));
            var types = assembly!.GetTypes()
                .Where(r => r.Namespace == "EmpTech.Camera.Data.Configurations" // 命名空间过滤
                            && !r.IsGenericType && r.BaseType!.IsGenericType // 其基类是泛型的
                            && r.BaseType.GetGenericTypeDefinition() ==
                            typeof(BaseEntityTypeConfiguration<>)) // 其基类的泛型是  typeof(BaseEntityTypeConfiguration<>)
                .ToList();

            foreach (var configurationInstance in types.Select(type => Activator.CreateInstance(type)!))
            {
                modelBuilder.ApplyConfiguration((dynamic)configurationInstance);
            }
        }
    }
}