using EmpTech.LicenseVerification;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EmpTech.LicenseVerification.Extensions
{
    public static class LicenseVerificationExtensions
    {
        public static void AddLicenseVerification(this IServiceCollection services)
        {
            services.AddSingleton<ILicenseValidator, LicenseParserLibWrapper>();
        }
    }
}