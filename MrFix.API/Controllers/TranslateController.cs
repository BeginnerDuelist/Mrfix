using Microsoft.AspNetCore.Mvc;
using MrFix.Services.Services.TranslationService;

[ApiController]
[Route("api/[controller]")]
public class TranslateController : ControllerBase
{
    private readonly ITranslationService _translator;

    public TranslateController(ITranslationService translator)
    {
        _translator = translator;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string text, [FromQuery] string lang = "en")
    {
        var translated = await _translator.TranslateAsync(text, lang);
        return Ok(new { original = text, translated });
    }
}
