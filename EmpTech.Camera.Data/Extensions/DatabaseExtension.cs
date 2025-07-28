using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmpTech.Camera.Data.Extensions
{
    /// <summary>
    /// DatabaseExtension
    /// </summary>
    public static class DatabaseExtension
    {
        /// <summary>
        /// 数据迁移
        /// </summary>
        /// <param name="app"></param>
        /// <param name="serviceProvider"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        public static void Mirate(this IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<EmpTechDbContext>>();
                var context = factory.CreateDbContext();
                //确保数据库,表等创建
                //context.Database.EnsureCreated();
                //如果有数据迁移则进行迁移
                var migrations = context.Database.GetPendingMigrations();
                if (migrations != null)
                {
                    context.Database.Migrate();
                }

                //种子数据
                EmpTechDbInitializer.Initialize(context);
            }
        }

        /// <summary>
        /// 注册数据相关的服务,默认使用SqlLite
        /// 需要其他数据库需要自己切换
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection AddDatabaseModule(this IServiceCollection services)
        {
            IConfiguration configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("Default");
            services.AddDbContextFactory<EmpTechDbContext>(options => options.UseSqlite(connectionString));

            return services;
        }
    }
}