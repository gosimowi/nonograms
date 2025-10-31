using NonogramGenerator.Domain.Nonogram.Models;
using NonogramGenerator.Domain.Nonogram.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace NonogramGenerator.Infrastructure.Nonogram;

public class ImageSharpNonogramGenerator : INonogramGenerator
{
    private const float BrightnessThreshold = 0.01f;
    private const float ContrastThreshold = 0.01f;
    private const float ContrastMargin = 1.0f;

    private const float LuminanceThreshold = 0.5f;
    private const float LuminanceRFactor = 0.299f;
    private const float LuminanceGFactor = 0.587f;
    private const float LuminanceBFactor = 0.114f;
    private const float FullLuminance = 255f;

    public (NonogramGrid grid, NonogramClues clues) Generate(Stream imageStream, int rows, int columns)
    {
        return process(imageStream, rows, columns, new NonogramGenerationOptions());
    }

    public (NonogramGrid grid, NonogramClues clues) process(Stream imageStream, int rows, int columns, NonogramGenerationOptions options)
    {
        imageStream.Position = 0;
        using var image = Image.Load<Rgba32>(imageStream);

        // Step 1: Convert to grayscale
        image.Mutate(ctx => ctx.Grayscale());

        // Step 2: Adjust brightness if needed
        if (Math.Abs(options.Brightness) > BrightnessThreshold)
        {
            image.Mutate(ctx => ctx.Brightness(options.Brightness));
        }

        // Step 3: Increase contrast to make features more distinct
        if (Math.Abs(options.Contrast - ContrastMargin) > ContrastThreshold)
        {
            image.Mutate(ctx => ctx.Contrast(options.Contrast));
        }

        // Step 4: Calculate optimal crop to maintain aspect ratio
        var targetAspect = (float)columns / rows;
        var sourceAspect = (float)image.Width / image.Height;

        int cropWidth = image.Width;
        int cropHeight = image.Height;

        if (sourceAspect > targetAspect)
        {
            // Image is wider than target - crop width
            cropWidth = (int)(image.Height * targetAspect);
        }
        else if (sourceAspect < targetAspect)
        {
            // Image is taller than target - crop height
            cropHeight = (int)(image.Width / targetAspect);
        }

        var cropX = (image.Width - cropWidth) / 2;
        var cropY = (image.Height - cropHeight) / 2;

        // Step 5: Crop and resize with high-quality resampler
        image.Mutate(ctx => ctx
            .Crop(new Rectangle(cropX, cropY, cropWidth, cropHeight))
            .Resize(new ResizeOptions
            {
                Size = new Size(columns, rows),
                Sampler = KnownResamplers.Lanczos3, // High quality downsampling
                Mode = ResizeMode.Stretch
            }));

        // Step 6: Optional edge detection for better feature preservation
        if (options.UseEdgeDetection)
        {
            image.Mutate(ctx => ctx
                .DetectEdges()
                .Invert()); // Invert after edge detection to get white background with black edges
        }

        // Step 7: Apply binary threshold for clean black/white conversion
        image.Mutate(ctx => ctx.BinaryThreshold(options.Threshold));

        // Step 8: Extract pixel data
        var cells = new bool[rows, columns];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                var pixel = image[c, r];
                var luminance = (LuminanceRFactor * pixel.R + LuminanceGFactor * pixel.G + LuminanceBFactor * pixel.B) / FullLuminance;
                cells[r, c] = luminance < LuminanceThreshold;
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
            var isInRow = grid.Cells[index, i];
            var isInColumn = grid.Cells[i, index];

            if (ShouldIncreaseRun(isRow, isInRow, isInColumn))
                run++;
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

    private bool ShouldIncreaseRun(bool isRow, bool isInRow, bool isInColumn) => (isRow && isInRow) || (!isRow && isInColumn);
}
