using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard
{
    public interface IIdCardReader
    {
        Task<bool> OpenAsync(int? timeout = null, CancellationToken cancellationToken = default);

        Task<IdCardEntity?> ReadAsync(int? timeout = null, CancellationToken cancellationToken = default);

        Task<bool> CloseAsync(int? timeout = null, CancellationToken cancellationToken = default);

        Task<bool> StopAsync(int? timeout = null, CancellationToken cancellationToken = default);
    }
}