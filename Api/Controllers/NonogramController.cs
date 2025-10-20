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
    private readonly INonogramGenerator ngen;
    private readonly INonogramRenderingService rend;

    public NonogramController(INonogramGenerator generator, INonogramRenderingService renderer)
    {
        ngen = generator;
        rend = renderer;
    }

    /// <summary>
    /// Generates a nonogram puzzle from an image
    /// </summary>
    [HttpPost("generate")]
    [Consumes("multipart/form-data")]
    [Produces("image/jpeg")]
    public async Task<IActionResult> Generate([FromForm] GenerateNonogramRequest r)
    {
        var c = r.Contrast; var t = r.Threshold;
        var b = r.Brightness; var u = r.UseEdgeDetection;
        var i = r.ImageFile; var rr = r.Rows; var cc = r.Columns;
        if (rr <= 0 || cc <= 0)
            return BadRequest("Invalid grid dimensions.");
        if (i == null || i.Length == 0)
            return BadRequest("Image file is required.");
        using var ms = new MemoryStream();
        await i.CopyToAsync(ms);
        var o = new NonogramGenerationOptions { Contrast = c, Threshold = t, Brightness = b, UseEdgeDetection = u };
        var (g, gc) = ngen.process(ms, rr, cc, o);
        var jpeg = rend.jpeg(g, gc);
        return File(jpeg, "image/jpeg", "nonogram.jpg");
    }
}