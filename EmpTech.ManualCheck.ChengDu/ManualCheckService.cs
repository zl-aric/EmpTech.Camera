using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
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

        public async Task<ManualCheckResult> UploadPhotoForCheckAsync(UploadParameters args)
        {
            try
            {
                _logger.LogInformation("开始上传人工审核照片, FileName={FileName}, BusinessNo={Sfzhm}", args.FileName,
                    args.Sfzhm);
                var fileId = await UploadAsync(args);
                _logger.LogInformation("上传成功，FILE_ID={FileId}，开始轮询查询状态", fileId);
                var (result, content) = await QueryUntilCompleteAsync(fileId);
                _logger.LogInformation("人工审核完成，FileId={FileId}", fileId);
                return new ManualCheckResult(result, content, fileId);
            }
            catch (ManualCheckException ex)
            {
                return new ManualCheckResult(false, ex.ErrorCode, string.Empty);
            }
            catch (Exception ex) when (ex is not ManualCheckException)
            {
                _logger.LogError(ex, "上传或查询过程中发生未知错误");
                return new ManualCheckResult(false, ManualCheckConstants.UnknownErrorCode, string.Empty);
            }
        }

        private async Task<string> UploadAsync(UploadParameters args)
        {
            var uploadClient = _factory.CreateClient("ManualCheck_Upload_Client");

            string jsonData = $@"{{
                ""ACTION"": ""UPLOAD"",
                ""DATA"": {{
                    ""UID"": ""{EscapeJsonString(_option.CurrentValue.UserId)}"",
                    ""DID"": ""{EscapeJsonString(_option.CurrentValue.DeviceId)}"",
                    ""PWD"": ""{EscapeJsonString(_option.CurrentValue.Password)}"",
                    ""PEOPLE_TYPE"": ""{EscapeJsonString(UploadParameters.PeopleType)}"",
                    ""USE_TYPE"": {UploadParameters.UseType},
                    ""FILE_NAME"": ""{EscapeJsonString(args.FileName)}"",
                    ""PAY_ID"": ""{EscapeJsonString(UploadParameters.PayId)}"",
                    ""SFZHM"": ""{EscapeJsonString(args.Sfzhm)}"",
                    ""PHONE"": ""{EscapeJsonString(UploadParameters.Phone)}"",
                    ""OPTION_INFOR"": ""{EscapeJsonString(UploadParameters.OptionInfo)}"",
                    ""JUST_SEND_TO_SERVER"": {UploadParameters.JustSendToServer.ToString().ToLower()},
                    ""FILE_BASE_INFOR"": ""{EscapeJsonString(args.FileBaseInfo)}"",
                    ""FILE_RESULT_BASE_INFOR"": ""{EscapeJsonString(args.FileBaseInfo)}""
                }}
            }}";

            string encodedJson = Uri.EscapeDataString(jsonData);
            string requestBody = $"json={encodedJson}";
            var content = new StringContent(requestBody, Encoding.UTF8, "application/x-www-form-urlencoded");

            HttpResponseMessage response;
            try
            {
                response = await uploadClient.PostAsync(_option.CurrentValue.Url, content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "上传请求失败");
                throw new ManualCheckException(ManualCheckConstants.UploadFailedErrorCode, "上传请求失败", ex);
            }

            string uploadResultStr = await response.Content.ReadAsStringAsync();
            JObject uploadObj;

            try
            {
                uploadObj = JObject.Parse(uploadResultStr);
            }
            catch (Exception ex)
            {
                this._logger.LogError("上传返回数据格式错误 无法进行Josn解析: {Response}", uploadResultStr);
                throw new ManualCheckException(ManualCheckConstants.UploadResponseFormatErrorCode,
                    "上传返回数据格式错误 无法进行Josn解析", ex);
            }

            if (uploadObj["RESULT"]?.ToString() != "0")
            {
                this._logger.LogError("上传返回错误，Result不为0: {Response}", uploadResultStr);
                var msg = uploadObj["MESSAGE"]?.ToString() ?? "上传失败";
                throw new ManualCheckException(ManualCheckConstants.UploadResponseErrorCode, $"上传失败: {msg}");
            }

            var fileId = uploadObj["DATA"]?["FILE_ID"]?.ToString();
            if (string.IsNullOrWhiteSpace(fileId))
            {
                this._logger.LogError("上传响应未返回 FILE_ID: {Response}", uploadResultStr);
                throw new ManualCheckException(ManualCheckConstants.UploadResponseMissingFileIdErrorCode,
                    "上传响应未返回 FILE_ID");
            }

            return fileId;
        }

        private async Task<(bool result, string content)> QueryUntilCompleteAsync(string fileId)
        {
            var queryClient = _factory.CreateClient("ManualCheck_Query_Client");
            int attempt = 0;

            while (attempt < _option.CurrentValue.MaxQueryAttempts)
            {
                attempt++;
                await Task.Delay(_option.CurrentValue.QueryIntervalSeconds * 1000);

                _logger.LogInformation("第 {Attempt} 次查询人工审核状态, FILE_ID={FileId}", attempt, fileId);

                JObject queryObj;
                try
                {
                    var queryJson = $@"{{
                ""ACTION"": ""QUERY_STATE"",
                ""DATA"": {{
                    ""UID"": ""{EscapeJsonString(_option.CurrentValue.UserId)}"",
                    ""DID"": ""{EscapeJsonString(_option.CurrentValue.DeviceId)}"",
                    ""PWD"": ""{EscapeJsonString(_option.CurrentValue.Password)}"",
                    ""FILE_ID"": ""{EscapeJsonString(fileId)}""
                }}
            }}";

                    string encodedJson = Uri.EscapeDataString(queryJson);
                    string requestBody = $"json={encodedJson}";
                    var content = new StringContent(requestBody, Encoding.UTF8, "application/x-www-form-urlencoded");

                    var response = await queryClient.PostAsync(_option.CurrentValue.Url, content);
                    response.EnsureSuccessStatusCode();

                    string queryResultStr = await response.Content.ReadAsStringAsync();
                    queryObj = JObject.Parse(queryResultStr);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "查询请求异常 (第 {Attempt} 次): {Message}", attempt, ex.Message);
                    throw new ManualCheckException(ManualCheckConstants.QueryFailedErrorCode, "查询请求异常", ex);
                }

                // 校验接口业务返回
                if (queryObj["RESULT"]?.ToString() != "0")
                {
                    var msg = queryObj["MSG"]?.ToString() ?? "接口返回失败";
                    _logger.LogWarning("查询请求返回错误: {msg}", msg);
                    return (false, msg);
                }

                var dataObj = queryObj["DATA"] as JObject;
                if (dataObj == null)
                {
                    _logger.LogWarning("查询响应缺少 DATA 节点: {Response}", queryObj.ToString());
                    continue;
                }

                var resultCode = dataObj["RESULT"]?.ToString() ?? "";
                var fileState = dataObj["FILE_STATE"]?.ToString() ?? "";
                var resultImg = dataObj["RESULT_IMG"]?.ToString() ?? "";

                if (resultCode == "0" && fileState == "9")
                {
                    return (true, resultImg);
                }
                else
                {
                    if (resultCode != "0")
                    {
                        var errorMsg = dataObj["ERROR_MSG"]?.ToString() ?? "";
                        return (false, errorMsg);
                    }
                }

                _logger.LogInformation("查询状态未完成 (FILE_STATE={State})，等待下一次查询", fileState);
            }

            // 超出最大查询次数仍未完成
            _logger.LogError("超过最大查询次数 ({MaxAttempts})，仍未返回成功状态", _option.CurrentValue.MaxQueryAttempts);
            throw new ManualCheckException(ManualCheckConstants.QueryTimeoutErrorCode, "查询超时或未返回成功状态");
        }
    }
}