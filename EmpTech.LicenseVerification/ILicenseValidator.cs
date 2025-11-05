using System;
using System.Runtime.InteropServices;

namespace EmpTech.LicenseVerification
{
    public interface ILicenseValidator
    {
        bool ValidateLicenseFile(string filePath, int maxThreads = 4);
    }
}