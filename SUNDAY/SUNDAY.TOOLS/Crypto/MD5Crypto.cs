using System.Text;

namespace SUNDAY.TOOLS.Crypto;

public static class MD5Crypto
{
    public static string Encrypt(this string input)
    {
        byte[] bytes = Encoding.Default.GetBytes(input);
        return Convert.ToBase64String(bytes);
    }

    public static string Decrypt(this string input)
    {
        byte[] bytes = Convert.FromBase64String(input);
        return Encoding.UTF8.GetString(bytes);
    }

}
