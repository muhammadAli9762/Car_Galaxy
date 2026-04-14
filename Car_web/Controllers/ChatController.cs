using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

public class ChatController : Controller
{
    private readonly GeminiService _gemini;

    public ChatController(GeminiService gemini)
    {
        _gemini = gemini;
    }
        
    [HttpPost]
    public async Task<IActionResult> Ask(string message)
    {
        var reply = await _gemini.AskGeminiAsync(message);
        return Json(new { response = reply });
    }

    public IActionResult Index()
    {
        return View();
    }
}
