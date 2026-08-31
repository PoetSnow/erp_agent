using System.Security.Cryptography;
using System.Text;

namespace NXAI.Integration.Application.Vendors.Al.Macrocura.AliyunGateway.Util;

internal static class MessageDigestUtil
{
    public static string Utf8ToIso88591(string value)
    {
        var utf8Bytes = Encoding.UTF8.GetBytes(value);
        return Encoding.GetEncoding("ISO-8859-1").GetString(utf8Bytes);
    }

    public static string Base64AndMD5(byte[] data)
    {
        using var md5 = MD5.Create();
        var hash = md5.ComputeHash(data);
        return Convert.ToBase64String(hash);
    }

    public static string HmacSha256Sign(string text, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(text));
        return Convert.ToBase64String(hash);
    }
}
