using NonogramGenerator.Domain.Nonogram.Models;

namespace NonogramGenerator.Domain.Nonogram.Services;

public interface INonogramGenerator
{
    (NonogramGrid grid, NonogramClues clues) Generate(Stream imageStream, int rows, int columns);
    (NonogramGrid grid, NonogramClues clues) Generate(Stream imageStream, int rows, int columns, NonogramGenerationOptions options);
}
