using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using EmpTech.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.XD;

/// <summary>
/// 雄帝照相服务包装器
/// </summary>
public class XdPhotoServiceWrapper
{
    private string _cacheToken;
    private string base_url;
    private IHttpClientFactory httpClientFactory;
    private string _cachePhotoId;

    public XdPhotoServiceWrapper(string base_url, IHttpClientFactory httpClientFactory)
    {
        this.base_url = base_url;
        this.httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// 客户端登录
    /// </summary>
    /// <param name="userName"></param>
    /// <param name="password"></param>
    /// <param name="clientType"></param>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<LoginItem>> LoginAsync(string userName, string password,
        ClientType clientType)
    {
        var data = new
        {
            username = userName,
            password = password,
            client_type = clientType,
            timestamp = GetTimeStamp()
        };
        var result = await CommandInvokeAsync<LoginItem>(101, data);
        if (result.Successed)
            _cacheToken = result!.Data!.token;
        return result;
    }

    /// <summary>
    /// 获取客户端信息
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<LoginItem>> GetClientInfoAsync(string token)
    {
        var data = new
        {
            timestamp = GetTimeStamp()
        };
        return await CommandInvokeAsync<LoginItem>(110, token);
    }

    /// <summary>
    /// 提交照片给后台检测
    /// </summary>
    /// <param name="std_id">检测标准编号</param>
    /// <param name="content_base64">jpg图片base64编码</param>
    /// <param name="raw_content_base64"></param>
    /// <param name="sfzhm">空</param>
    /// <param name="sfrgqztg"></param>
    /// <param name="tj">0 - 正常，1 - 特检</param>
    /// <param name="tjyy">特检原因</param>
    /// <param name="name"></param>
    /// <param name="strAcceptNo"></param>
    /// <param name="mp"></param>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<UploadItem>> UploadAsync(int std_id, string content_base64,
        string raw_content_base64,
        string sfzhm, string name, string strAcceptNo, string mp, string sfrgqztg, int tj = 0, string tjyy = null)
    {
        var data = new
        {
            std_id = std_id,
            policy_id = std_id,
            content_base64 = content_base64,
            raw_content_base64 = raw_content_base64,
            tj = tj,
            tjyy = tjyy,
            sfzhm = sfzhm,
            name = name,
            timestamp = GetTimeStamp(),
            accept_no = strAcceptNo,
            xpall = mp,
            sfrgqztg = sfrgqztg
        };
        var result = await CommandInvokeAsync<UploadItem>(106, data);
        if (result.Successed)
            _cachePhotoId = result.Data!.photo_id;
        return result;
    }

    /// <summary>
    /// 查询检测结果
    /// </summary>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<PhotoQcItem>> QueryAsync(string photoId = "")
    {
        var data = new
        {
            photo_id = !string.IsNullOrEmpty(photoId) ? photoId : _cachePhotoId,
            timestamp = GetTimeStamp()
        };

        var result = await CommandInvokeAsync<PhotoQcItem>(107, data);
        return result;
    }

    /// <summary>
    /// 客户端编辑
    /// </summary>
    /// <param name="lxr"></param>
    /// <param name="lxdh"></param>
    /// <param name="lxdz"></param>
    /// <returns></returns>
    public async Task<EmpTechResult> ClientEditAsync(string lxr, string lxdh, string lxdz)
    {
        var data = new
        {
            lxr = lxr,
            lxdh = lxdh,
            lxdz = lxdz,
            timestamp = GetTimeStamp()
        };
        return await CommandInvokeAsync(103, data);
    }

    /// <summary>
    /// 修改密码
    /// </summary>
    /// <param name="username"></param>
    /// <param name="password"></param>
    /// <param name="next_password"></param>
    /// <returns></returns>
    public async Task<EmpTechResult> ClientChangePwdAsync(string username, string password, string next_password)
    {
        var passportMd5 = BitConverter.ToString(MD5.HashData(Encoding.UTF8.GetBytes(password.Trim())));
        var data = new
        {
            username = username,
            password = passportMd5.ToLower().Replace("-", ""),
            next_password = next_password,
            timestamp = GetTimeStamp()
        };
        return await CommandInvokeAsync(102, data);
    }

    /// <summary>
    /// 获取列表信息
    /// </summary>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<List<StdItem>>> GetStdListAsync()
    {
        var data = new
        {
            timestamp = GetTimeStamp()
        };

        return await CommandInvokeAsync<List<StdItem>>(104, data);
    }

    /// <summary>
    /// 获取历史信息
    /// </summary>
    /// <param name="date"></param>
    /// <param name="filter"></param>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<List<PhotoQcItem>>> GetClientHistoryAsync(string date, int filter)
    {
        var data = new
        {
            date = date,
            filter = filter,
            timestamp = GetTimeStamp()
        };
        return await CommandInvokeAsync<List<PhotoQcItem>>(108, data);
    }

    /// <summary>
    /// 机器审批登录
    /// </summary>
    /// <param name="username"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    public async Task<EmpTechGenericityResult<MachineLoginItem>> MachineQcLogin(string username, string password)
    {
        _cacheToken = "";
        var data = new
        {
            username = username,
            password = password,
            client_type = ClientType.MachineAgent,
            timestamp = GetTimeStamp()
        };
        var result = await CommandInvokeAsync<MachineLoginItem>(201, data);
        if (result.Successed)
        {
            _cacheToken = result.Data!.token;
        }

        return result;
    }

    /// <summary>
    /// 机器审批开始
    /// </summary>
    /// <returns></returns>
    public async Task<EmpTechResult> MachineQcStart()
    {
        var data = new
        {
            timestamp = GetTimeStamp()
        };
        return await CommandInvokeAsync(203, data);
    }

    public async Task<EmpTechResult> MachineQcPause()
    {
        var data = new
        {
            timestamp = GetTimeStamp()
        };
        return await CommandInvokeAsync(204, data);
    }

    /// <summary>
    /// 机器审批推出
    /// </summary>
    /// <returns></returns>
    public async Task<EmpTechResult> MachineQcLogout(string username)
    {
        var data = new
        {
            username = username,
            timestamp = GetTimeStamp()
        };
        return await CommandInvokeAsync(205, data);
    }

    public async Task<EmpTechResult> MachineQcSubmit(int photo_id, string sfzhm, int result_code, string result_message)
    {
        var data = new
        {
            photo_id = photo_id,
            sfzhm = sfzhm,
            result_code = result_code,
            result_message = result_message,
            timestamp = GetTimeStamp()
        };

        return await CommandInvokeAsync(202, data);
    }


    public async Task<EmpTechResult> ConfirmResults(string photo_id)
    {
        var data = new
        {
            photo_id = photo_id,
            result_code = 0
        };
        return await CommandInvokeAsync(115, data);
    }


    public async Task<EmpTechResult> UploadManager(string photo_id)
    {
        var data = new
        {
            photo_id = photo_id,
        };

        var result = await CommandInvokeAsync<PhotoQcItem>(116, data);
        return result;
    }

    private static int GetTimeStamp()
    {
        var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
        return Convert.ToInt32(ts.TotalSeconds);
    }

    private async Task<EmpTechResult> CommandInvokeAsync(int code, object data)
    {
        var url = base_url + "/pc/api";
        var requestObj = new Dictionary<string, object>
        {
            ["code"] = code,
            ["params"] = data
        };

        using var client = httpClientFactory.CreateClient();
        if (!string.IsNullOrEmpty(_cacheToken))
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_cacheToken}");
        var response = await client.PostAsJsonAsync(url, requestObj);
        response.EnsureSuccessStatusCode();
        var responseStr = await response.Content.ReadAsStringAsync();
        var jo = JObject.Parse(responseStr);
        var isOk = jo["ok"].Value<bool>();
        return isOk
            ? new EmpTechResult()
            : new EmpTechResult(false, jo["message"].Value<string>());
    }

    private async Task<EmpTechGenericityResult<T>> CommandInvokeAsync<T>(int code, object data)
    {
        var url = base_url + "/pc/api";
        var requestObj = new Dictionary<string, object>
        {
            ["code"] = code,
            ["params"] = data
        };

        using var client = httpClientFactory.CreateClient();
        if (!string.IsNullOrEmpty(_cacheToken))
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_cacheToken}");
        var response = await client.PostAsJsonAsync(url, requestObj);
        response.EnsureSuccessStatusCode();
        var responseStr = await response.Content.ReadAsStringAsync();
        var jo = JObject.Parse(responseStr);
        var isOk = jo["ok"].Value<bool>();
        return isOk
            ? new EmpTechGenericityResult<T>(true, "", JsonConvert.DeserializeObject<T>(jo["data"].ToString()))
            : new EmpTechGenericityResult<T>(false, jo["message"].Value<string>());
    }
}