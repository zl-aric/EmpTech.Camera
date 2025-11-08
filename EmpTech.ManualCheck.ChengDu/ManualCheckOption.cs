using EmpTech.Core.Option;

namespace EmpTech.ManualCheck.ChengDu
{
    public class ManualCheckOption:BaseOption<ManualCheckOption>
    {
        /// <summary>
        /// 最大查询次数
        /// </summary>
        public int MaxQueryAttempts { get; set; }

        /// <summary>
        /// 查询间隔时间秒
        /// </summary>
        public int QueryIntervalSeconds { get; set; }


        /// <summary>
        /// 人检接口地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 人检平台的用户ID
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 人检平台的密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 人检平台的设备ID
        /// </summary>
        public string DeviceId { get; set; }

        public ManualCheckOption()
        {
            Url = "http://10.65.16.151:8089/bussiness/photo/aspx/PhotoClientService.aspx";
            UserId = "default_user";
            Password = "default_password";
            DeviceId = "default_device";
            MaxQueryAttempts = 10;
            QueryIntervalSeconds = 2;
        }
    }
}
