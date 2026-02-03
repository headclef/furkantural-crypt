using furkantural_crypt.Models;
using furkantural_crypt.Services;
using Microsoft.AspNetCore.Mvc;

namespace furkantural_crypt.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CryptController(IEncryptionService encryptionService, ILogService logService) : ControllerBase
{
    [HttpPost("Encrypt")]
    public async Task<IActionResult> Encrypt([FromBody] CryptRequest request)
    {
        var result = encryptionService.Encrypt(request.Text ?? string.Empty);

        if (result.Success)
        {
            await logService.Success("API Encrypt", "Text encrypted via API.");
            return Ok(new CryptResponse { Success = true, Data = result.Data, Message = "Encryption successful." });
        }
        else
        {
            var logMsg = !string.IsNullOrEmpty(result.InternalMessage) ? result.InternalMessage : "No internal message.";
            if (string.IsNullOrEmpty(result.InternalMessage) && result.Errors.Any()) logMsg = string.Join(", ", result.Errors);

            await logService.Error("API Encrypt Failed", logMsg);
            
            return BadRequest(new CryptResponse { Success = false, Message = result.Errors.FirstOrDefault() ?? "Encryption failed." });
        }
    }

    [HttpPost("Decrypt")]
    public async Task<IActionResult> Decrypt([FromBody] CryptRequest request)
    {
        var result = encryptionService.Decrypt(request.Text ?? string.Empty);

        if (result.Success)
        {
            await logService.Success("API Decrypt", "Text decrypted via API.");
            return Ok(new CryptResponse { Success = true, Data = result.Data, Message = "Decryption successful." });
        }
        else
        {
            var logMsg = !string.IsNullOrEmpty(result.InternalMessage) ? result.InternalMessage : "No internal message.";
            if (string.IsNullOrEmpty(result.InternalMessage) && result.Errors.Any()) logMsg = string.Join(", ", result.Errors);

            await logService.Error("API Decrypt Failed", logMsg);

            return BadRequest(new CryptResponse { Success = false, Message = result.Errors.FirstOrDefault() ?? "Decryption failed." });
        }
    }
}
