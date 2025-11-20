using EmpTech.Core.Option;

namespace EmpTech.HXWebService
{
    /// <summary>
    /// 航信接口配置项
    /// </summary>
    public class HXWebServiceOption : BaseOption<HXWebServiceOption>
    {
        public HXWebServiceOption()
        {
            this.Url = "http://127.0.0.1:8080/eecmisws/services/eecmisws.eecmiswsHttpSoap11Endpoint/";
            this.Timeout = 100000;
            this.SessionType = HXGetSessionType.ByCert;
            this.SessionIdTimeout = 15;
            this.CertStartPath = "/home/it0/LinuxCertificateTool/start.sh";
            this.CertUrl = "http://127.0.0.1:7788/GetCertificateInfoPKCS7";
            this.UserName = "test1234";
            this.Password = "test1234";
            this.MasterUploadEnabled = true;
        }

        /// <summary>
        /// 地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 超时时间（毫秒），默认 100000ms（与 ASMX 默认一致）
        /// </summary>
        public int Timeout { get; set; }

        /// <summary>
        /// 获取Session的方式
        /// </summary>
        public HXGetSessionType SessionType { get; set; }

        /// <summary>
        /// Session 超时时间（分钟）航信默认时间为20分钟，为了保险起见这里设置为15分钟
        /// </summary>
        public int SessionIdTimeout { get; set; } 

        /// <summary>
        /// 探针启动路径
        /// </summary>
        public string CertStartPath { get; set; }
        
        /// <summary>
        /// // 当SessionType 为ByCert 时有效，获取证书的URL
        /// </summary>
        public string? CertUrl { get; set; }

        /// <summary>
        /// 当SessionType为ByUserAndPwd 时有效，用户名
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 当SessionType为ByUserAndPwd 时有效，密码
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// 母片是否上传
        /// </summary>
        public bool MasterUploadEnabled { get; set; }
    }
}