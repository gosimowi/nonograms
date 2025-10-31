using Microsoft.AspNetCore.Components.Forms;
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
    private readonly INonogramRenderingService _renderService;

    public NonogramController(INonogramGenerator generator, INonogramRenderingService renderer)
    {
        _generator = generator;
        _renderService = renderer;
    }

    /// <summary>
    /// Generates a nonogram puzzle from an image
    /// </summary>
    [HttpPost("generate")]
    [Consumes("multipart/form-data")]
    [Produces("image/jpeg")]
    public async Task<IActionResult> Generate([FromForm] GenerateNonogramRequest request)
    {
        if (!Validate(request, out var errorMessage))
            return BadRequest(new { Error = errorMessage });

        var imageFile = request.ImageFile;
        var rows = request.Rows;
        var columns = request.Columns;

        using var ms = new MemoryStream();
        await imageFile.CopyToAsync(ms);

        var options = new NonogramGenerationOptions
        {
            Contrast = request.Contrast,
            Threshold = request.Threshold,
            Brightness = request.Brightness,
            UseEdgeDetection = request.UseEdgeDetection
        };
        var (grid, gridColor) = _generator.process(ms, rows, columns, options);
        var jpegStream = _renderService.RenderNonogramToJpegStream(grid, gridColor);
        return File(jpegStream, "image/jpeg", "nonogram.jpg");
    }

    private bool Validate(GenerateNonogramRequest request, out string errorMessage)
    {
        var validations = new List<(bool, string)>
        {
            (request.Rows <= 0 || request.Columns <= 0, "Invalid grid dimensions."),
            (request.ImageFile == null || request.ImageFile.Length == 0, "Image file is required."),
            (request.Contrast is < 0.1f or > 10.0f, "Contrast must be between 0.1 and 10.0."),
            (request.Threshold is < 0.0f or > 1.0f, "Threshold must be between 0.0 and 1.0."),
            (request.Brightness is < -1.0f or > 1.0f, "Brightness must be between -1.0 and 1.0.")
        };

        foreach (var (condition, error) in validations)
        {
            if (condition) continue;

            errorMessage = error;
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}