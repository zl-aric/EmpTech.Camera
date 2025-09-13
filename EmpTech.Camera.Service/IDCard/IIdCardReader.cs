using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard
{
    public interface IIdCardReader
    {
        Task<bool> OpenAsync(int? timeout = null);

        Task<IdCardEntity?> ReadAsync(int? timeout = null);

        Task<bool> CloseAsync(int? timeout = null);

        Task<bool> StopAsync(int? timeout = null);
    }
}