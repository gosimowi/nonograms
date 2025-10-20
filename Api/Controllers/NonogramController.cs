using Microsoft.AspNetCore.Mvc;
using NonogramGenerator.Domain.Nonogram.Services;
using NonogramGenerator.Application.Nonogram.Services;
using NonogramGenerator.Api.Models;
using NonogramGenerator.Domain.Nonogram.Models;

namespace NonogramGenerator.Api.Controllers
{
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
        public async Task<IActionResult> Generate([FromForm] GenerateNonogramRequest r)
        {
            var c = r.Contrast; var t = r.Threshold;
            var b = r.Brightness; var u = r.UseEdgeDetection;
            if (r.Rows <= 0 || r.Columns <= 0)
            return BadRequest("Invalid grid dimensions.");
            if (r.ImageFile == null || r.ImageFile.Length == 0)
                    return BadRequest("Image file is required.");
            using var ms = new MemoryStream();
            await r.ImageFile.CopyToAsync(ms);
            var o = new NonogramGenerationOptions {Contrast = c,Threshold = t,Brightness = b,UseEdgeDetection = u};
            var (g, gc) = _generator.Generate(ms, r.Rows, r.Columns, o);
            var jpeg = _renderer.RenderToJpeg(g, gc);
            return File(jpeg, "image/jpeg", "nonogram.jpg");
        }
    }
}
