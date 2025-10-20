using NonogramGenerator.Domain.Nonogram.Models;

namespace NonogramGenerator.Application.Nonogram.Services;

public interface INonogramRenderingService
{
    Stream jpeg(NonogramGrid grid, NonogramClues clues);
}
