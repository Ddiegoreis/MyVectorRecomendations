using Microsoft.AspNetCore.Mvc;
using MyVectorStore.Services;
using MyVectorStore.ViewModels;

namespace MyVectorStore.Controllers;

[ApiController]
[Route("v1/[controller]")]
public class RecomendationsController(IRecomendationService service) : ControllerBase
{
    private readonly IRecomendationService _service = service;

    [HttpPost("seed")]
    public async Task<IActionResult> Seed(CancellationToken ct)
    {
        await _service.SeedFromProductsAsync(ct);
        return Ok(new { message = "Seed completed" });
    }

    [HttpPost("prompt")]
    public async Task<IActionResult> Prompt([FromBody] QuestionViewModel model, CancellationToken ct)
    {
        var recs = await _service.SearchByPromptAsync(model.Prompt, 3, ct);
        var result = recs.Select(x => new { x.Title, x.Category });
        return Ok(result);
    }
}
