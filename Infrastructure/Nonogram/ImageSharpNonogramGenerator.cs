using NonogramGenerator.Domain.Nonogram.Models;
using NonogramGenerator.Domain.Nonogram.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace NonogramGenerator.Infrastructure.Nonogram;

public class ImageSharpNonogramGenerator : INonogramGenerator
{
    public (NonogramGrid grid, NonogramClues clues) Generate(Stream imageStream, int rows, int columns)
    {
        imageStream.Position = 0;
        using var image = Image.Load<Rgba32>(imageStream);
        image.Mutate(ctx => ctx.Resize(new ResizeOptions
        {
            Size = new Size(columns, rows),
            Sampler = KnownResamplers.NearestNeighbor
        }));

        var cells = new bool[rows, columns];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                var pixel = image[c, r];
                var luminance = (0.299f * pixel.R + 0.587f * pixel.G + 0.114f * pixel.B) / 255f;
                cells[r, c] = luminance < 0.5f;
            }
        }

        var grid = new NonogramGrid(rows, columns, cells);
        var clues = GenerateClues(grid);
        return (grid, clues);
    }

    private NonogramClues GenerateClues(NonogramGrid grid)
    {
        var rowClues = new List<IReadOnlyList<int>>(grid.Rows);
        for (int r = 0; r < grid.Rows; r++)
            rowClues.Add(ExtractLine(grid, r, true));
        var colClues = new List<IReadOnlyList<int>>(grid.Columns);
        for (int c = 0; c < grid.Columns; c++)
            colClues.Add(ExtractLine(grid, c, false));
        return new NonogramClues(rowClues, colClues);
    }

    private IReadOnlyList<int> ExtractLine(NonogramGrid grid, int index, bool isRow)
    {
        var result = new List<int>();
        int run = 0;
        int length = isRow ? grid.Columns : grid.Rows;
        for (int i = 0; i < length; i++)
        {
            bool filled = isRow ? grid.Cells[index, i] : grid.Cells[i, index];
            if (filled) run++;
            else if (run > 0)
            {
                result.Add(run);
                run = 0;
            }
        }
        if (run > 0) result.Add(run);
        if (result.Count == 0) result.Add(0);
        return result;
    }
}
