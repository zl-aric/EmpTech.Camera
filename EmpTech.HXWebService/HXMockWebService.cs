namespace EmpTech.HXWebService;

public class HXMockWebService : IHXWebService
{
    public Task<string> GetBusinessNoAsync(string prefix, string areaCode)
    {
        throw new NotImplementedException();
    }

    public Task SavePaperPhotoAsync(PhotoUploadModel model)
    {
        throw new NotImplementedException();
    }

    public Task<string> UnimethodAsync(string funccode, string args, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}