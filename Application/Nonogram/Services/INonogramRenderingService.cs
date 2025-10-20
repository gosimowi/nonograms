using NonogramGenerator.Domain.Nonogram.Models;

namespace NonogramGenerator.Application.Nonogram.Services;

public interface INonogramRenderingService
{
    Stream RenderToJpeg(NonogramGrid grid, NonogramClues clues);
}
