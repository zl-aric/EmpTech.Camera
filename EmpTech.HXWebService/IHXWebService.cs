namespace EmpTech.HXWebService;

public interface IHXWebService
{
    Task<string> GetBusinessNoAsync(string prefix, string areaCode);

    Task SavePaperPhotoAsync(PhotoUploadModel model);

    Task<string> UnimethodAsync(string funccode, string args,
        CancellationToken cancellationToken = default);
}