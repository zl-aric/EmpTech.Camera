namespace EmpTech.HXWebService;

public class HXMockWebService : IHXWebService
{
    public Task<string> GetCertAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult("TestCertificate");
    }

    public Task<string> GetBusinessNoAsync(string prefix, string areaCode)
    {
        var no = new Random().Next(0, 9999);
        var businessNo = $"{prefix}{areaCode}{no:D4}";
        return Task.FromResult(businessNo);
    }

    public Task SavePaperPhotoAsync(PhotoUploadModel model)
    {
        return Task.CompletedTask;
    }

    public Task<string> UnimethodAsync(string funccode, string args, CancellationToken cancellationToken = default)
    {
        return Task.FromResult("");
    }
}