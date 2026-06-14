using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Controllers
{
    [Route("[controller]/[action]")]
    public class TranslationController : Controller
    {
        private readonly ITextTranslationService _svc;
        public TranslationController(ITextTranslationService svc) => _svc = svc;

        public class TranslateTextsRequest
        {
            public string Target { get; set; } = "en";
            public string? Source { get; set; } // optional
            public List<string> Texts { get; set; } = new();
        }
        public class TranslateTextsResponse
        {
            public string Target { get; set; } = "";
            public List<string> Translated { get; set; } = new();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // wykorzystamy token z formularza
        public async Task<IActionResult> TranslateTexts([FromBody] TranslateTextsRequest body, CancellationToken ct)
        {
            if (body.Texts is null || body.Texts.Count == 0)
                return BadRequest("No texts.");

            var outTexts = await _svc.TranslateAsync(body.Texts, body.Target, body.Source, ct);
            return Json(new TranslateTextsResponse { Target = body.Target, Translated = outTexts.ToList() });
        }
    }
}
