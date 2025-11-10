namespace EmpTech.ManualCheck.ChengDu
{
    public class ManualCheckMockService : IManualCheckService
    {
        public async Task<ManualCheckResult> UploadPhotoForCheckAsync(UploadParameters args)
        {
            await Task.Delay(5000);
            // return new ManualCheckResult(true, args.FileBaseInfo,$"MCTest{DateTime.Now.Ticks}");
            return new ManualCheckResult(false, "", $"MCTest{DateTime.Now.Ticks}");
        }
    }
}
