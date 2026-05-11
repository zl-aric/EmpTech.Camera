using System.ComponentModel;

namespace EmpTech.PhotoStore.Plugins.HangXin
{
    public enum HXGetSessionType
    {
        /// <summary>
        /// 通过证书获取session
        /// </summary>
        [Description("通过证书")]
        ByCert = 0,

        /// <summary>
        /// 通过用户名密码获取session
        /// </summary>
        [Description("通过账密")]
        ByUserAndPwd = 1
    }
}