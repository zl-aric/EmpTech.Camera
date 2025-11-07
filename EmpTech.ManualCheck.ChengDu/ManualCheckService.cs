using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;

namespace EmpTech.ManualCheck.ChengDu
{
    public class ManualCheckService : IManualCheckService
    {
        private readonly ILogger<ManualCheckService> _logger;
        private readonly IHttpClientFactory _factory;
        private readonly IOptionsMonitor<ManualCheckOption> _option;

        public ManualCheckService(ILogger<ManualCheckService> logger,
            IHttpClientFactory factory,
            IOptionsMonitor<ManualCheckOption> option)
        {
            _logger = logger;
            _factory = factory;
            _option = option;
        }

        private string EscapeJsonString(string value)
        {
            return value?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "";
        }


        public async ValueTask<(bool result, string content)> UploadPhotoForCheck(UploadParameters args)
        {
            #region 照片上传
            var uploadClient = _factory.CreateClient("ManualCheck_Upload_Client");

            string jsonData = $@"{{
                ""ACTION"": ""UPLOAD"",
                ""DATA"": {{
                    ""UID"": ""{EscapeJsonString(this._option.CurrentValue.UserId)}"",
                    ""DID"": ""{EscapeJsonString(this._option.CurrentValue.DeviceId)}"",
                    ""PWD"": ""{EscapeJsonString(this._option.CurrentValue.Password)}"",
                    ""PEOPLE_TYPE"": ""{EscapeJsonString(args.PeopleType)}"",
                    ""USE_TYPE"": {args.UseType},
                    ""FILE_NAME"": ""{EscapeJsonString(args.FileName)}"",
                    ""PAY_ID"": ""{EscapeJsonString(args.PayId)}"",
                    ""SFZHM"": ""{EscapeJsonString(args.Sfzhm)}"",
                    ""PHONE"": ""{EscapeJsonString(args.Phone)}"",
                    ""OPTION_INFOR"": ""{EscapeJsonString(args.OptionInfo)}"",
                    ""JUST_SEND_TO_SERVER"": {args.JustSendToServer},
                    ""FILE_BASE_INFOR"": ""{EscapeJsonString(args.FileBaseInfo)}"",
                    ""FILE_RESULT_BASE_INFOR"": ""{EscapeJsonString(args.FileBaseInfo)}"",
                }}
            }}";

            string encodedJson = Uri.EscapeDataString(jsonData);
            string requestBody = $"json={encodedJson}";
            var content = new StringContent(requestBody, Encoding.UTF8, "application/x-www-form-urlencoded");
            content.Headers.ContentLength = requestBody.Length;
            var response = await uploadClient.PostAsync(this._option.CurrentValue.Url, content);
            response.EnsureSuccessStatusCode();

            string uploadResultStr = await response.Content.ReadAsStringAsync();
            var uploadObj = JObject.Parse(uploadResultStr);
            if (uploadObj["RESULT"].ToString() != "0")
            {
                return (false, uploadObj["MESSAGE"]?.ToString() ?? "上传失败");
            }
            var uploadDataObj = JObject.Parse(uploadObj["DATA"].ToString());
            var fileId = uploadDataObj["FILE_ID"]?.ToString() ?? "";

            #endregion

            #region  查询是否处理完成
            //上传成功，开始查询
            await Task.Delay(2000);//等2秒再查
            var queryClient = _factory.CreateClient("ManualCheck_Query_Client");

            var queryJson = $@"{{
                ""ACTION"": ""QUERY_STATE"",
                ""DATA"": {{
                    ""UID"": ""{EscapeJsonString(this._option.CurrentValue.UserId)}"",
                    ""DID"": ""{EscapeJsonString(this._option.CurrentValue.DeviceId)}"",
                    ""PWD"": ""{EscapeJsonString(this._option.CurrentValue.Password)}"",
                    ""FILE_ID"": ""{EscapeJsonString(fileId)}""
                }}
            }}";

            string encodedQueryJson = Uri.EscapeDataString(queryJson);
            string requestQueryBody = $"json={encodedQueryJson}";

            var queryContent = new StringContent(requestQueryBody, Encoding.UTF8, "application/x-www-form-urlencoded");
            queryContent.Headers.ContentLength = requestBody.Length;

            var queryResponse = await queryClient.PostAsync(this._option.CurrentValue.Url, queryContent);
            queryResponse.EnsureSuccessStatusCode();

            string queryResultStr = await queryResponse.Content.ReadAsStringAsync();
            var queryObj = JObject.Parse(queryResultStr);
            if (queryObj["RESULT"].ToString() != "0")
            {
                return (false, queryObj["MESSAGE"]?.ToString() ?? "查询失败");
            }

            var queryDataObj = JObject.Parse(queryObj["DATA"].ToString());
            if (queryDataObj["RESULT"].ToString() != "0")
            {
                return (false, queryObj["ERROR_MSG"]?.ToString() ?? "查询失败");
            }

            string resultstatus = queryDataObj["FILE_STATE"].ToString();
            if (resultstatus == "9")
            {
                return (true, queryDataObj["RESULT_IMG"].ToString());
            }

            return (false, "");
            #endregion
        }
    }
}
