using furkantural_crypt.Models;
using furkantural_crypt.Services;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Authorization;

namespace furkantural_crypt.Controllers;

public class BaseController(
    IEncryptionService encryptionService, 
    ILogService logService
) : Controller
{
    private readonly IEncryptionService _encryptionService = encryptionService;
    private readonly ILogService _logService = logService;

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Error(ErrorViewModel viewModel)
    {
        return await Task.FromResult(View(viewModel));
    }

    [HttpPost]
    [AllowAnonymous]
    public IActionResult SetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
        );

        return LocalRedirect(returnUrl);
    }

    [HttpPost]
    public async Task<IActionResult> Encrypt([FromBody] string text)
    {
        var result = _encryptionService.Encrypt(text);
        
        if (result.Success)
        {
            await _logService.Success("Text encrypted", "Encryption operation successful.");
        }
        else
        {
            // Log developer message if exists, otherwise user message
            var logMsg = !string.IsNullOrEmpty(result.InternalMessage) ? result.InternalMessage : "No internal message provided.";
            if (string.IsNullOrEmpty(result.InternalMessage) && result.Errors.Any()) logMsg = string.Join(", ", result.Errors);

            await _logService.Error("Encryption failed", logMsg);
        }

        return Json(result);
    }

    [HttpPost]
    public async Task<IActionResult> Decrypt([FromBody] string text)
    {
        var result = _encryptionService.Decrypt(text);

        if (result.Success)
        {
            await _logService.Success("Text decrypted", "Decryption operation successful.");
        }
        else
        {
            var logMsg = !string.IsNullOrEmpty(result.InternalMessage) ? result.InternalMessage : "No internal message provided.";
            if (string.IsNullOrEmpty(result.InternalMessage) && result.Errors.Any()) logMsg = string.Join(", ", result.Errors);
            
            await _logService.Error("Decryption failed", logMsg);
        }

        return Json(result);
    }
}
