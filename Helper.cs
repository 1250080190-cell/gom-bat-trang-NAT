using System.Security.Cryptography;
using System.Text;

namespace WebApp.Services;
public static class Helper
{
    public static byte[] Hash(string plantext)
    {
        using(HashAlgorithm algorithm = SHA512.Create())
        {
            return algorithm.ComputeHash(Encoding.ASCII.GetBytes(plantext));
        }
    }

    public static byte[] Hash(string salt, string password)
    {
        return Hash(salt + "@$!?" + password);
    }
}