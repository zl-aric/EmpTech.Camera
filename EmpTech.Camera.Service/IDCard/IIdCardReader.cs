using Newtonsoft.Json.Linq;

namespace EmpTech.Camera.Service.IDCard
{
    public interface IIdCardReader
    {
        Task<bool> OpenAsync();

        Task<JObject> ReadAsync();

        Task<bool> CloseAsync();

        Task<bool> StopAsync();
    }
}
