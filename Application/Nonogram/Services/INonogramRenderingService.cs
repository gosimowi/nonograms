using NonogramGenerator.Domain.Nonogram.Models;

namespace NonogramGenerator.Application.Nonogram.Services;

public interface INonogramRenderingService
{
    Stream RenderNonogramToJpegStream(NonogramGrid grid, NonogramClues clues);
}
