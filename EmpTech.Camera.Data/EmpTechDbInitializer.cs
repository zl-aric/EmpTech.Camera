using EmpTech.Camera.Data.Enities;
using NETCore.Encrypt;

namespace EmpTech.Camera.Data
{
    public static class EmpTechDbInitializer
    {
        public static async void Initialize(EmpTechDbContext context)
        {
            if (!context.Accounts.Any())
            {
                Account account = new()
                {
                    UserName = "admin",
                    Description = "系统初始化",
                    PassWord = EncryptProvider.Md5("Xd@emp1024")
                };
                context.Accounts.Add(account);
            }
        }
    }
}
