using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpTech.HXWebService
{
    public enum HXGetSessionType
    {
        /// <summary>
        /// 通过证书获取session
        /// </summary>
        ByCert = 0,
        /// <summary>
        /// 通过用户名密码获取session
        /// </summary>
        ByUserAndPwd = 1
    }
}
