using System.Security.Cryptography;
using System.Text;

namespace GreetingMailStudio.Services;

public static class DpapiHelper
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("GreetingMailStudio.Dpapi.v1");

    public static string Protect(string plainText, bool useDpapi)
    {
        if (string.IsNullOrEmpty(plainText)) return "";
        if (!useDpapi) return Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));

        byte[] data = Encoding.UTF8.GetBytes(plainText);
        byte[] protectedBytes = ProtectedData.Protect(data, Entropy, DataProtectionScope.CurrentUser);
        return "DPAPI:" + Convert.ToBase64String(protectedBytes);
    }

    public static string Unprotect(string stored)
    {
        if (string.IsNullOrEmpty(stored)) return "";
        if (stored.StartsWith("DPAPI:", StringComparison.Ordinal))
        {
            byte[] protectedBytes = Convert.FromBase64String(stored[6..]);
            byte[] data = ProtectedData.Unprotect(protectedBytes, Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(data);
        }
        return Encoding.UTF8.GetString(Convert.FromBase64String(stored));
    }
}
