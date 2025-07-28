using EmpTech.Camera.Data.Base;
using EmpTech.Camera.Data.Enities;
using EmpTech.Camera.Utils;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EmpTech.Camera.Data
{
    /// <summary>
    /// 数据库 上下文
    /// </summary>
    /// <param name="options"></param>
    /// <param name="accountService"></param>
    public class EmpTechDbContext(DbContextOptions<EmpTechDbContext> options) : DbContext(options)
    {
        public DbSet<Account> Accounts { get; set; }

        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ////配置Entity的Configuration
            ApplyConfiguration(modelBuilder);
            base.OnModelCreating(modelBuilder);
        }

        private void ApplyConfiguration(ModelBuilder modelBuilder)
        {
            var assembly = Assembly.GetAssembly(typeof(BaseEntityTypeConfiguration<>));
            var types = assembly!.GetTypes().Where(r => r.Namespace == "EmpTech.Camera.Data.Configurations" // 命名空间过滤
                                            && !r.IsGenericType && r.BaseType!.IsGenericType // 其基类是泛型的
                                            && r.BaseType.GetGenericTypeDefinition().Equals(typeof(BaseEntityTypeConfiguration<>)))// 其基类的泛型是  typeof(BaseEntityTypeConfiguration<>)
                                            .ToList();

            foreach (var type in types)
            {
                dynamic configurationInstance = Activator.CreateInstance(type)!;
                modelBuilder.ApplyConfiguration(configurationInstance);
            }
        }
    }
}
