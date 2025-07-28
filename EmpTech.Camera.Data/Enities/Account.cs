using EmpTech.Camera.Data.Base;

namespace EmpTech.Camera.Data.Enities
{
    /// <summary>
    /// Account
    /// </summary>
    public class Account : BaseEntity
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string PassWord { get; set; }
    }
}
