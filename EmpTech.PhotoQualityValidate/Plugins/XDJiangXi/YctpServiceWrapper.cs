using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using EmpTech.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;

namespace EmpTech.QualityValidate.Plugins.XDJiangXi;

/// <summary>
/// 一窗通拍(YCTP)服务包装器，使用SM2/SM4加密通信
/// </summary>
public class YCTPServiceWrapper
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _publicKey;
    private readonly string _privateKey;

    public YCTPServiceWrapper(IHttpClientFactory httpClientFactory, string publicKey, string privateKey)
    {
        _httpClientFactory = httpClientFactory;
        _publicKey = publicKey;
        _privateKey = privateKey;
    }

    /// <summary>
    /// 上传照片到一窗通拍
    /// </summary>
    public async Task<EmpTechGenericityResult<string>> UploadAsync(
        string uploadUrl, string userSecretCode, string idCardNumber, string idCardName,
        string photoBase64, string mpBase64, int picType)
    {
        try
        {
            var objs = new JArray();
            var obj = new JObject();
            obj["fileName"] = idCardNumber + ".jpg";
            obj["photoData"] = "data:image/jpeg;base64," + photoBase64;
            obj["code"] = userSecretCode;
            obj["picType"] = picType;
            obj["isMainPhoto"] = 1;
            obj["name"] = idCardName;
            obj["isSpecial"] = 0;

            var objmp = new JObject();
            objmp["fileName"] = idCardNumber + "_MP.jpg";
            objmp["photoData"] = string.IsNullOrEmpty(mpBase64) ? "" : "data:image/jpeg;base64," + mpBase64;
            objmp["code"] = userSecretCode;
            objmp["picType"] = 4;
            objmp["isMainPhoto"] = 0;
            objmp["name"] = idCardName;
            objmp["isSpecial"] = 0;

            objs.Add(obj);
            objs.Add(objmp);

            var plaintext = objs.ToString();

            // SM4加密数据
            var sm4Key = GenerateSm4Key();
            var encryptedData = Sm4EcbEncrypt(sm4Key, plaintext);

            // SM2加密SM4密钥
            var sm2Util = new Sm2CryptoUtil(_publicKey, _privateKey);
            var encryptedKey = sm2Util.Encrypt(Encoding.UTF8.GetBytes(sm4Key));

            var request = new JObject();
            request["dataObjectJson"] = encryptedData;
            request["secret"] = encryptedKey;
            request["publicKey"] = _publicKey;

            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(request.ToString(), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(uploadUrl, content);
            var responseStr = await response.Content.ReadAsStringAsync();

            var responseObj = JObject.Parse(responseStr);
            var responseDataJson = responseObj["dataObjectJson"]?.ToString() ?? "";
            var responseSecret = responseObj["secret"]?.ToString() ?? "";

            // SM2解密SM4密钥
            var decryptSm4Key = sm2Util.Decrypt(responseSecret);

            // SM4解密返回数据
            var decryptedStr = Sm4Decrypt(decryptSm4Key, responseDataJson);

            if (decryptedStr == "{}")
                return new EmpTechGenericityResult<string>(false, "未获得检测结果");

            var decryptedObj = JObject.Parse(decryptedStr);
            var stateType = decryptedObj["stateType"]?.ToString() ?? "";

            if (stateType != "success")
                return new EmpTechGenericityResult<string>(false, decryptedObj["stateMsg"]?.ToString() ?? "上传失败");

            var stateValues = JObject.Parse(decryptedObj["stateValue"]?.ToString() ?? "{}");
            var picNums = stateValues["picNums"]?[picType.ToString()]?.ToString() ?? "";

            return new EmpTechGenericityResult<string>(true, "", picNums);
        }
        catch (Exception ex)
        {
            return new EmpTechGenericityResult<string>(false, $"一窗通拍上传异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 查询一窗通拍检测结果
    /// </summary>
    public async Task<YctpQueryResult> QueryAsync(string queryUrl, string ipAddress, string photoSerial)
    {
        try
        {
            var obj = new JObject();
            obj["ipAddress"] = ipAddress;
            obj["photoID"] = photoSerial;

            var sm4Key = GenerateSm4Key();
            var encryptedData = Sm4EcbEncrypt(sm4Key, obj.ToString());

            var sm2Util = new Sm2CryptoUtil(_publicKey, _privateKey);
            var encryptedKey = sm2Util.Encrypt(Encoding.UTF8.GetBytes(sm4Key));

            var request = new JObject();
            request["dataObjectJson"] = encryptedData;
            request["secret"] = encryptedKey;
            request["publicKey"] = _publicKey;

            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(request.ToString(), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(queryUrl, content);
            var responseStr = await response.Content.ReadAsStringAsync();

            var responseObj = JObject.Parse(responseStr);
            var responseDataJson = responseObj["dataObjectJson"]?.ToString() ?? "";
            var responseSecret = responseObj["secret"]?.ToString() ?? "";

            var decryptSm4Key = sm2Util.Decrypt(responseSecret);
            var decryptedStr = Sm4Decrypt(decryptSm4Key, responseDataJson);

            if (decryptedStr == "{}")
                return new YctpQueryResult { Status = YctpQueryStatus.NoResult, Message = "未获得检测结果" };

            var decryptedObj = JObject.Parse(decryptedStr);
            var stateType = decryptedObj["stateType"]?.ToString() ?? "";

            if (stateType == "info")
                return new YctpQueryResult { Status = YctpQueryStatus.Waiting, Message = "检测中" };

            if (stateType != "success")
                return new YctpQueryResult
                    { Status = YctpQueryStatus.Failed, Message = decryptedObj["stateMsg"]?.ToString() ?? "检测失败" };

            return new YctpQueryResult { Status = YctpQueryStatus.Success, Message = "" };
        }
        catch (Exception ex)
        {
            return new YctpQueryResult { Status = YctpQueryStatus.Failed, Message = ex.ToString() };
        }
    }

    #region SM4加密解密

    /// <summary>
    /// 生成随机SM4密钥(32位十六进制字符串 = 16字节)
    /// </summary>
    private static string GenerateSm4Key()
    {
        var random = new SecureRandom();
        var keyBytes = new byte[16];
        random.NextBytes(keyBytes);
        return BitConverter.ToString(keyBytes).Replace("-", "");
    }

    /// <summary>
    /// SM4 ECB加密，返回大写十六进制字符串
    /// </summary>
    private static string Sm4EcbEncrypt(string hexKey, string plaintext)
    {
        var keyBytes = HexToBytes(hexKey);
        var plainBytes = Encoding.UTF8.GetBytes(plaintext);

        var engine = new SM4Engine();
        // 手动PKCS7填充
        var padded = AddPkcs7Padding(plainBytes, 16);
        var output = new byte[padded.Length];

        for (int i = 0; i < padded.Length; i += 16)
        {
            engine.Init(true, new KeyParameter(keyBytes));
            engine.ProcessBlock(padded, i, output, i);
        }

        return BitConverter.ToString(output).Replace("-", "");
    }

    /// <summary>
    /// SM4解密，输入十六进制密文和十六进制密钥，返回明文
    /// 先尝试ECB模式，失败则尝试CBC模式
    /// </summary>
    private static string Sm4Decrypt(string hexKey, string hexCipherText)
    {
        var keyBytes = HexToBytes(hexKey);
        var cipherBytes = HexToBytes(hexCipherText);

        // ECB模式解密
        try
        {
            var engine = new SM4Engine();
            var output = new byte[cipherBytes.Length];

            for (int i = 0; i < cipherBytes.Length; i += 16)
            {
                engine.Init(false, new KeyParameter(keyBytes));
                engine.ProcessBlock(cipherBytes, i, output, i);
            }

            // 移除PKCS7填充
            var unpadded = RemovePkcs7Padding(output);
            return Encoding.UTF8.GetString(unpadded);
        }
        catch
        {
            // ECB失败，尝试CBC模式（IV取密钥前16字节）
            try
            {
                var iv = new byte[16];
                Array.Copy(keyBytes, iv, 16);
                var output = new byte[cipherBytes.Length];

                for (int i = 0; i < cipherBytes.Length; i += 16)
                {
                    // CBC: 先XOR前一密文块，再解密
                    var block = new byte[16];
                    Array.Copy(cipherBytes, i, block, 0, 16);

                    var decrypted = new byte[16];
                    var engine = new SM4Engine();
                    engine.Init(false, new KeyParameter(keyBytes));
                    engine.ProcessBlock(block, 0, decrypted, 0);

                    // XOR with IV
                    for (int j = 0; j < 16; j++)
                        output[i + j] = (byte)(decrypted[j] ^ iv[j]);

                    // 更新IV为当前密文块
                    Array.Copy(cipherBytes, i, iv, 0, 16);
                }

                var unpadded = RemovePkcs7Padding(output);
                return Encoding.UTF8.GetString(unpadded);
            }
            catch
            {
                throw new InvalidOperationException("SM4解密失败: ECB和CBC模式均不匹配");
            }
        }
    }

    private static byte[] AddPkcs7Padding(byte[] data, int blockSize)
    {
        var paddingSize = blockSize - (data.Length % blockSize);
        var padded = new byte[data.Length + paddingSize];
        Array.Copy(data, padded, data.Length);
        for (int i = data.Length; i < padded.Length; i++)
            padded[i] = (byte)paddingSize;
        return padded;
    }

    private static byte[] RemovePkcs7Padding(byte[] data)
    {
        var paddingSize = data[^1];
        if (paddingSize < 1 || paddingSize > 16)
            return data;
        var result = new byte[data.Length - paddingSize];
        Array.Copy(data, result, result.Length);
        return result;
    }

    private static byte[] HexToBytes(string hex)
    {
        if (hex.Length % 2 != 0)
            throw new ArgumentException("十六进制字符串长度必须为偶数");

        var bytes = new byte[hex.Length / 2];
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
        return bytes;
    }

    #endregion

    #region SM2加密解密

    /// <summary>
    /// SM2加密解密工具类 (C1C3C2格式)
    /// </summary>
    private class Sm2CryptoUtil
    {
        private readonly string _publicKeyHex;
        private readonly string _privateKeyHex;

        public Sm2CryptoUtil(string publicKeyHex, string privateKeyHex)
        {
            _publicKeyHex = publicKeyHex;
            _privateKeyHex = privateKeyHex;
        }

        /// <summary>
        /// SM2加密，返回十六进制字符串
        /// </summary>
        public string Encrypt(byte[] plainBytes)
        {
            var x9 = Org.BouncyCastle.Asn1.X9.ECNamedCurveTable.GetByName("sm2p256v1");
            var domainParams = new ECDomainParameters(x9.Curve, x9.G, x9.N, x9.H, x9.GetSeed());

            var pubKeyBytes = HexToBytes(_publicKeyHex);
            var pubPoint = x9.Curve.DecodePoint(pubKeyBytes);
            var pubKeyParams = new ECPublicKeyParameters(pubPoint, domainParams);

            var engine = new SM2Engine();
            engine.Init(true, new ParametersWithRandom(pubKeyParams, new SecureRandom()));
            var encrypted = engine.ProcessBlock(plainBytes, 0, plainBytes.Length);

            return BitConverter.ToString(encrypted).Replace("-", "");
        }

        /// <summary>
        /// SM2解密，返回解密后的UTF-8字符串
        /// </summary>
        public string Decrypt(string cipherHex)
        {
            var x9 = Org.BouncyCastle.Asn1.X9.ECNamedCurveTable.GetByName("sm2p256v1");
            var domainParams = new ECDomainParameters(x9.Curve, x9.G, x9.N, x9.H, x9.GetSeed());

            var privKeyBytes = HexToBytes(_privateKeyHex);
            var privKeyParams = new ECPrivateKeyParameters(new BigInteger(1, privKeyBytes), domainParams);

            var cipherBytes = HexToBytes(cipherHex);
            var engine = new SM2Engine();
            engine.Init(false, privKeyParams);
            var decrypted = engine.ProcessBlock(cipherBytes, 0, cipherBytes.Length);

            return Encoding.UTF8.GetString(decrypted);
        }
    }

    #endregion
}

/// <summary>
/// 一窗通拍查询结果
/// </summary>
public class YctpQueryResult
{
    public YctpQueryStatus Status { get; set; }
    public string Message { get; set; } = "";
}

/// <summary>
/// 一窗通拍查询状态
/// </summary>
public enum YctpQueryStatus
{
    /// <summary>成功</summary>
    Success,
    /// <summary>等待中</summary>
    Waiting,
    /// <summary>失败</summary>
    Failed,
    /// <summary>未获得结果</summary>
    NoResult
}
