using System.Net.Http.Json;
using EmpTech.Core;
using EmpTech.PhotoStore.Bases;
using EmpTech.PhotoStore.Interfaces;
using FluentFTP;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmpTech.PhotoStore.Implementations.FTP
{
    /// <summary>
    /// FTP上传插件
    /// </summary>
    [PluginMetadata(
        name: "FTPPlugin",
        version: "1.21.0430.1",
        description: "FTP上传插件",
        functions: [PluginConstants.UploadPhotoFunc],
        photoTypes: [])]
    public class PluginService : IPhotoStorePlugin
    {
        private readonly IOptionsMonitor<PluginOption> _option;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="factory"></param>
        /// <param name="option"></param>
        public PluginService(ILogger<PluginService> logger, IHttpClientFactory factory,
            IOptionsMonitor<PluginOption> option)
        {
            this.Logger = logger;
            this.HttpClientFactory = factory;
            this._option = option;
        }

        public IHttpClientFactory HttpClientFactory { get; init; }
        public ILogger Logger { get; init; }
        public PluginMetadata PluginMetadata => IPhotoStorePlugin.GetMetadata<PluginService>();

        public async Task<EmpTechResult> InvokeAsync(string func, object args)
        {
            return func switch
            {
                PluginConstants.UploadPhotoFunc => await UploadPhotoAsync(args as UploadPhotoArgs),
                _ => throw new NotImplementedException($"{this.PluginMetadata.Description}不支持{func}"),
            };
        }

        public async Task<EmpTechResult> UploadPhotoAsync(UploadPhotoArgs? args)
        {
            try
            {
                var fileName = this._option.CurrentValue.NameType switch
                {
                    "1" => string.IsNullOrEmpty(args!.IdCardNo) ? args.PassportNo : args.IdCardNo,
                    "0" => args!.SerialNumber,
                    _ => ""
                };

                var remotePath = this._option.CurrentValue.TagetFolder;
                if (this._option.CurrentValue.FolderType == "1")
                {
                    remotePath += "/" + DateTime.Now.ToString("yyyyMMdd");
                }
                else
                {
                    remotePath += "/" + DateTime.Now.ToString("yyyyMM/dd");
                }

                using var client = CreateFTPClient();
                client.Connect();
                if (this._option.CurrentValue.PhotoType is "0" or "2")
                {
                    client.UploadFile(args!.PhotoPath,
                        Path.Combine(remotePath, fileName + Path.GetExtension(args!.PhotoPath)),
                        FtpRemoteExists.Overwrite, true);
                }

                if (this._option.CurrentValue.PhotoType is "1" or "2")
                {
                    client.UploadFile(args!.OrigPhotoPath,
                        Path.Combine(remotePath, fileName + "_ORG" + Path.GetExtension(args!.OrigPhotoPath)),
                        FtpRemoteExists.Overwrite, true);
                }

                client.Disconnect();
                return await Task.FromResult(new EmpTechResult(true));
            }
            catch (Exception e)
            {
                var message = $"{this.PluginMetadata.Description}照片上传失败,错误明细:{e}";
                this.Logger.LogError(message);
                return await Task.FromResult(new EmpTechResult(false, message));
            }
        }


        private FtpClient CreateFTPClient()
        {
            var client = new FtpClient
            {
                Host = this._option.CurrentValue.Ip,
                Port = this._option.CurrentValue.Port,
                Credentials = new System.Net.NetworkCredential(this._option.CurrentValue.User,
                    this._option.CurrentValue.Password),
            };
            client.Config.EncryptionMode = (FtpEncryptionMode)this._option.CurrentValue.EncryptionMode;
            return client;
        }
    }
}