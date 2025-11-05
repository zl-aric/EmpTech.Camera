// See https://aka.ms/new-console-template for more information
using EmpTech.LicenseVerification;
using EmpTech.LicenseVerification.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

var collection = new ServiceCollection();
collection.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(dispose: true));
collection.AddLicenseVerification();


var serviceProvider = collection.BuildServiceProvider();
var licenseValidator = serviceProvider.GetService<ILicenseValidator>();

if (licenseValidator == null)
{
    Console.WriteLine("Failed to get ILicenseValidator service.");
    return;
}
else
{
    var result = licenseValidator.ValidateLicenseFile("202511040001.lic");
    Console.WriteLine("验证结果:" + result);
}

Console.ReadLine();