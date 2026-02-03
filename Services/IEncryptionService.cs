using furkantural_crypt.Wrappers;

namespace furkantural_crypt.Services;

public interface IEncryptionService
{
    Result<string> Encrypt(string value);
    Result<string> Decrypt(string value);
}
