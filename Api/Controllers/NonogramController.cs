using Microsoft.AspNetCore.Mvc;
using NonogramGenerator.Domain.Nonogram.Services;
using NonogramGenerator.Application.Nonogram.Services;
using NonogramGenerator.Api.Models;
using NonogramGenerator.Domain.Nonogram.Models;

namespace NonogramGenerator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NonogramController : ControllerBase
{
    private readonly INonogramGenerator _generator;
    private readonly INonogramRenderingService _renderer;

    public NonogramController(INonogramGenerator generator, INonogramRenderingService renderer)
    {
        _generator = generator;
        _renderer = renderer;
    }

    /// <summary>
    /// Generates a nonogram puzzle from an image
    /// </summary>
    [HttpPost("generate")]
    [Consumes("multipart/form-data")]
    [Produces("image/jpeg")]
    public async Task<IActionResult> Generate([FromForm] GenerateNonogramRequest request)
    {
        if (request.Rows <= 0 || request.Columns <= 0)
            return BadRequest("Invalid grid dimensions.");
        
        if (request.ImageFile == null || request.ImageFile.Length == 0)
            return BadRequest("Image file is required.");

        using var ms = new MemoryStream();
        await request.ImageFile.CopyToAsync(ms);

        var options = new NonogramGenerationOptions
        {
            Contrast = request.Contrast,
            Threshold = request.Threshold,
            Brightness = request.Brightness,
            UseEdgeDetection = request.UseEdgeDetection
        };

        var (grid, clues) = _generator.Generate(ms, request.Rows, request.Columns, options);
        var jpeg = _renderer.RenderToJpeg(grid, clues);
        return File(jpeg, "image/jpeg", "nonogram.jpg");
    }
}
