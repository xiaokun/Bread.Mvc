using System.Security.Cryptography;
using System.Text;

namespace Bread.Utility;

public class RSAHelper
{
    public static (string publicKey, string privateKey) CreateKeys()
    {
        using var rsa = RSA.Create(2048);
        var privateKey = Convert.ToBase64String(rsa.ExportRSAPrivateKey());
        var publicKey = Convert.ToBase64String(rsa.ExportRSAPublicKey());
        return (publicKey, privateKey);
    }

    /// <summary>
    /// 加密
    /// </summary>
    /// <param name="publicKey">公钥</param>
    /// <param name="data">要加密的数据</param>
    /// <returns>加密后的数据</returns>
    public static string Encrypt(string publicKey, string data)
    {
        using var rsa = RSA.Create(2048);
        rsa.ImportRSAPublicKey(Convert.FromBase64String(publicKey), out _);
        var bytes = Encoding.UTF8.GetBytes(data);
        var encryptedBytes = rsa.Encrypt(bytes, RSAEncryptionPadding.OaepSHA256);
        return Convert.ToBase64String(encryptedBytes);
    }

    /// <summary>
    /// 解密
    /// </summary>
    /// <param name="privateKey">私钥</param>
    /// <param name="data">加密数据</param>
    /// <returns>解密后的数据</returns>
    public static string Decrypt(string privateKey, string data)
    {
        using var rsa = RSA.Create(2048);
        rsa.ImportRSAPrivateKey(Convert.FromBase64String(privateKey), out _);
        var encryptedBytes = Convert.FromBase64String(data);
        var decryptedBytes = rsa.Decrypt(encryptedBytes, RSAEncryptionPadding.OaepSHA256);
        return Encoding.UTF8.GetString(decryptedBytes);
    }

    /// <summary>
    /// RSA私钥签名
    /// </summary>
    /// <param name="privateKey">私钥</param>
    /// <param name="data">要签名的数据</param>
    /// <returns>签名数据</returns>
    public static string SignData(string privateKey, string data)
    {
        using var rsa = RSA.Create(2048);
        rsa.ImportRSAPrivateKey(Convert.FromBase64String(privateKey), out _);
        var bytes = Encoding.UTF8.GetBytes(data);
        var signatureBytes = rsa.SignData(bytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pss);
        return Convert.ToBase64String(signatureBytes);
    }

    /// <summary>
    /// 验证RSA签名
    /// </summary>
    /// <param name="publicKey">公钥</param>
    /// <param name="data">原始数据</param>
    /// <param name="signatureData">签名数据</param>
    /// <returns></returns>
    public static bool VerifyData(string publicKey, string data, string signatureData)
    {
        using var rsa = RSA.Create(2048);
        rsa.ImportRSAPublicKey(Convert.FromBase64String(publicKey), out _);
        var bytes = Encoding.UTF8.GetBytes(data);
        var signatureBytes = Convert.FromBase64String(signatureData);
        return rsa.VerifyData(bytes, signatureBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pss);
    }
}