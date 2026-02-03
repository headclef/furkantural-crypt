using furkantural_crypt.Wrappers;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace furkantural_crypt.Services;

public partial class EncryptionService : IEncryptionService
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public EncryptionService(IConfiguration configuration)
    {
        var keyString = configuration["EncryptionConfiguration:Key"];
        var ivString = configuration["EncryptionConfiguration:IV"];

        _key = Encoding.UTF8.GetBytes(keyString ?? "E546C8DF278CD5931069B522E695D4F2"); // Fallback for safety (though config should supply it)
        _iv = Encoding.UTF8.GetBytes(ivString ?? "A2C46DD81522E695"); // 16 chars for AES IV
    }

    public Result<string> Encrypt(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return Result<string>.Fail("Lütfen şifrelenecek bir metin girin.", "Input value was empty.");
        }

        string salt1;
        string salt2;
        string textToEncrypt;

        // Regex to check for format: 4 digits : text : 4 digits
        var match = MyRegex().Match(value);

        if (match.Success)
        {
            salt1 = match.Groups[1].Value;
            textToEncrypt = match.Groups[2].Value;
            salt2 = match.Groups[3].Value;
        }
        else
        {
            var random = new Random();
            salt1 = random.Next(1000, 10000).ToString();
            salt2 = random.Next(1000, 10000).ToString();
            textToEncrypt = value;
        }

        var saltedText = $"{salt1}{textToEncrypt}{salt2}";
        var encrypted = EncryptString(saltedText);

        return Result<string>.Ok($"{salt1}:{encrypted}:{salt2}");
    }

    public Result<string> Decrypt(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return Result<string>.Fail("Lütfen çözülecek bir şifre girin.", "Input value was empty.");
        }

        var match = MyEncryptedRegex().Match(value);
        if (!match.Success)
        {
             return Result<string>.Fail("Üzgünüz, şifreyi çözemedik. Biz şifrelememiş olabilir miyiz?", "Invalid format. Expected regex match failed.");
        }

        string salt1 = match.Groups[1].Value;
        string encryptedText = match.Groups[2].Value;
        string salt2 = match.Groups[3].Value;

        try
        {
            var decryptedFull = DecryptString(encryptedText);
            // decryptedFull format is supposed to be: salt1 + text + salt2
            // We need to verify if it starts with salt1 and ends with salt2 to "validate" integrity loosely
            
            if (!decryptedFull.StartsWith(salt1) || !decryptedFull.EndsWith(salt2))
            {
                return Result<string>.Fail("Şifre çözüldü fakat veri bütünlüğü bozuk görünüyor.", "Salt mismatch. Decrypted content did not match expected salts.");
            }

            // Remove salts to get original text
            var originalText = decryptedFull.Substring(salt1.Length, decryptedFull.Length - salt1.Length - salt2.Length);
            return Result<string>.Ok(originalText);
        }
        catch (CryptographicException)
        {
            return Result<string>.Fail("Şifreleme anahtarı geçersiz veya veri bozuk.", "CryptographicException: Decryption failed.");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail("Bir hata oluştu.", $"Exception: {ex.Message}");
        }
    }

    private string EncryptString(string plainText)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = _key;
            aesAlg.IV = _iv;

            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }
    }

    private string DecryptString(string cipherText)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = _key;
            aesAlg.IV = _iv;

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
        }
    }

    [GeneratedRegex("^(\\d{4}):(.*):(\\d{4})$")]
    private static partial Regex MyRegex();

    [GeneratedRegex("^(\\d{4}):(.*):(\\d{4})$")]
    private static partial Regex MyEncryptedRegex();
}
