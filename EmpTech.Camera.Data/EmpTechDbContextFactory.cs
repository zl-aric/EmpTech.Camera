using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EmpTech.Camera.Data
{
    public class EmpTechDbContextFactory : IDesignTimeDbContextFactory<EmpTechDbContext>
    {
        public EmpTechDbContext CreateDbContext(string[] args)
        {
            // 通常我们会从项目目录下的 appsettings.json 读取连接字符串
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // 当前工作目录
                .AddJsonFile("appsettings.json")              // 加载配置文件
                .Build();

            var connectionString = configuration.GetConnectionString("Default");

            var optionsBuilder = new DbContextOptionsBuilder<EmpTechDbContext>();
            optionsBuilder.UseSqlite(connectionString);

            return new EmpTechDbContext(optionsBuilder.Options);
        }
    }
}
