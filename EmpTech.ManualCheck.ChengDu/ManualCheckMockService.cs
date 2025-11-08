namespace EmpTech.ManualCheck.ChengDu
{
    public class ManualCheckMockService : IManualCheckService
    {
        public async Task<ManualCheckResult> UploadPhotoForCheckAsync(UploadParameters args)
        {
            await Task.Delay(1000);
            return new(true, args.FileBaseInfo);
        }
    }
}
