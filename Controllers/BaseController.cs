using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using furkantural_crypt.Models;

namespace furkantural_crypt.Controllers;

public class BaseController(ILogger<BaseController> logger, Services.IEncryptionService encryptionService, Services.ILogService logService) : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Encrypt([FromBody] string text)
    {
        // IP loglaması için HttpContext'e ihtiyaç var, LogService bunu halledecek.
        // Ama async olduğu için action'ı async Task<IActionResult> yapmalıyız.
        
        var result = encryptionService.Encrypt(text);
        
        if (result.Success)
        {
            await logService.Success("Text encrypted", "Encryption operation successful.");
        }
        else
        {
            // Log developer message if exists, otherwise user message
            var logMsg = !string.IsNullOrEmpty(result.InternalMessage) ? result.InternalMessage : "No internal message provided.";
            if (string.IsNullOrEmpty(result.InternalMessage) && result.Errors.Any()) logMsg = string.Join(", ", result.Errors);

            await logService.Error("Encryption failed", logMsg);
        }

        return Json(result);
    }

    [HttpPost]
    public async Task<IActionResult> Decrypt([FromBody] string text)
    {
        var result = encryptionService.Decrypt(text);

        if (result.Success)
        {
            await logService.Success("Text decrypted", "Decryption operation successful.");
        }
        else
        {
            // Log developer message if exists, otherwise user message
            var logMsg = !string.IsNullOrEmpty(result.InternalMessage) ? result.InternalMessage : "No internal message provided.";
            if (string.IsNullOrEmpty(result.InternalMessage) && result.Errors.Any()) logMsg = string.Join(", ", result.Errors);
            
            await logService.Error("Decryption failed", logMsg);
        }

        return Json(result);
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
