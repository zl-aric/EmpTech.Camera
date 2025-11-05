using System;
using System.Runtime.InteropServices;

namespace EmpTech.LicenseVerification
{
    public interface ILicenseValidator
    {
        bool ValidateLicenseFile(int maxThreads = 4);
    }
}