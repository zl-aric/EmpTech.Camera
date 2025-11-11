namespace EmpTech.ManualCheck.ChengDu
{
    public class ManualCheckMockService : IManualCheckService
    {
        public async Task<ManualCheckResult> UploadPhotoForCheckAsync(UploadParameters args)
        {
            await Task.Delay(5000);
            var random = new Random();
            var randomNumber = random.Next(0, 11);
            return randomNumber >= 4
                ? new ManualCheckResult(true, args.FileBaseInfo, $"MCTest{DateTime.Now.Ticks}")
                : new ManualCheckResult(false, "", $"MCTest{DateTime.Now.Ticks}");
        }
    }
}