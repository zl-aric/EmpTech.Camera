using EmpTech.Camera.Data;
using EmpTech.Camera.Service.Lifetime;
using EmpTech.Camera.Utils;
using Microsoft.EntityFrameworkCore;
using NETCore.Encrypt;

namespace EmpTech.Camera.Service.Logic
{
    /// <summary>
    /// 账号服务
    /// </summary>
    /// <param name="contextFactory"></param>
    public class AccountService(IDbContextFactory<EmpTechDbContext> contextFactory) : ITransientService
    {
        private string _currentAccount;

        /// <summary>
        /// 当前登录用户
        /// </summary>
        public string CurrentAccount
        {
            get
            {
                return string.IsNullOrEmpty(_currentAccount) ? EmpTechUnity.SystemUser : _currentAccount;
            }
        }

        public bool IsLogined { get; private set; }

        public async Task<bool> Login(string username, string password)
        {
            var context = await contextFactory.CreateDbContextAsync();
            var passwordMd5str = EncryptProvider.Md5(password);
            if (await context.Accounts.FirstOrDefaultAsync(r => r.UserName == username && r.PassWord == passwordMd5str) != null)
            {
                _currentAccount = username;
                IsLogined = true;
                return true;
            }
            else
            {
                _currentAccount = string.Empty;
                IsLogined = false;
                return false;
            }
        }
    }
}