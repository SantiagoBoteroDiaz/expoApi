using ApiIA.Models;
using ApiIA.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiIA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly GeminiService _geminiService;

    public ChatController(GeminiService geminiService)
    {
        _geminiService = geminiService;
    }

    [HttpPost("send")]
    public async Task<IActionResult> Send(ChatRequest request)
    {
        try
        {
            var response = await _geminiService.SendMessageAsync(request.Message);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = ex.Message
            });
        }
    }
}