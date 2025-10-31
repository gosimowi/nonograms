using NonogramGenerator.Domain.Nonogram.Models;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;

namespace NonogramGenerator.Application.Nonogram.Services;

public class ImageSharpNonogramRenderingService : INonogramRenderingService
{
    private readonly Font _font;

    public ImageSharpNonogramRenderingService()
    {

        var fontFamily = SystemFonts.Collection.Families
            .FirstOrDefault(f => f.Name.Contains("Mono") || f.Name.Contains("Courier") || f.Name.Contains("Consolas"));

        if (fontFamily == null)
        {
            fontFamily = SystemFonts.Collection.Families.First();
        }

        _font = fontFamily.CreateFont(12);
    }

    public Stream RenderNonogramToJpegStream(NonogramGrid grid, NonogramClues clues)
    {
        var cellSize = CalculateCellSize(clues);
        var (marginLeft, marginTop, charWidth, lineHeight, maxRowClueTextLength) = CalculateMargins(clues, cellSize);

        var width = marginLeft + grid.Columns * cellSize + 5;
        var height = marginTop + grid.Rows * cellSize + 5;

        using var image = new Image<Rgba32>(width, height, Color.White);
        image.Mutate(context =>
        {
            DrawGrid(context, grid, cellSize, marginLeft, marginTop);
            FillCells(context, grid, cellSize, marginLeft, marginTop);
            DrawRowClues(context, grid, clues, marginTop, cellSize, lineHeight, maxRowClueTextLength);
            DrawColumnClues(context, grid, clues, marginLeft, marginTop, cellSize, charWidth, lineHeight);
        });

        var ms = new MemoryStream();
        image.SaveAsJpeg(ms);
        ms.Position = 0;
        return ms;
    }

    private int CalculateCellSize(NonogramClues clues)
    {
        var maxClueValue = GetMaxClueValue(clues);
        var digitCount = maxClueValue.ToString().Length;
        var cellSize = 20 + (digitCount - 1) * 5;
        return Math.Max(20, Math.Min(40, cellSize));
    }

    private (int marginLeft, int marginTop, float charWidth, float lineHeight, int maxRowClueTextLength) CalculateMargins(NonogramClues clues, int cellSize)
    {
        var maxColClueCount = clues.ColumnClues.Max(cc => cc.Count(n => n > 0));
        var charWidth = _font.Size * 0.6f;
        var lineHeight = _font.Size * 1.2f;
        var maxRowClueTextLength = clues.RowClues
            .Select(rc => string.Join(" ", rc.Where(n => n > 0)))
            .Max(s => s.Length);
        var marginLeft = (int)(maxRowClueTextLength * charWidth) + 5;
        var marginTop = (int)(maxColClueCount * lineHeight) + 10;

        return (marginLeft, marginTop, charWidth, lineHeight, maxRowClueTextLength);
    }

    private static void DrawGrid(IImageProcessingContext ctx, NonogramGrid grid, int cellSize, int marginLeft, int marginTop)
    {
        for (int rowIndex = 0; rowIndex <= grid.Rows; rowIndex++)
        {
            int y = GetSize(cellSize, rowIndex, marginTop);
            int thickness = GetThickness(rowIndex);
            ctx.Fill(Color.Black, new RectangleF(marginLeft, y - thickness / 2f, grid.Columns * cellSize, thickness));
        }
        for (int columnIndex = 0; columnIndex <= grid.Columns; columnIndex++)
        {
            int x = GetSize(cellSize, columnIndex, marginLeft);
            int thickness = GetThickness(columnIndex);
            ctx.Fill(Color.Black, new RectangleF(x - thickness / 2f, marginTop, thickness, grid.Rows * cellSize));
        }
    }

    private static int GetThickness(int index) => index % 5 == 0 ? 3 : 1;
    private static int GetSize(int cellSize, int cellCount, int margin) => margin + cellCount * cellSize;

    private void FillCells(IImageProcessingContext ctx, NonogramGrid grid, int cellSize, int marginLeft, int marginTop)
    {
        for (int r = 0; r < grid.Rows; r++)
        {
            for (int c = 0; c < grid.Columns; c++)
            {
                if (grid.Cells[r, c])
                {
                    int x = marginLeft + c * cellSize + 1;
                    int y = marginTop + r * cellSize + 1;
                    ctx.Fill(Color.Black, new RectangleF(x, y, cellSize - 2, cellSize - 2));
                }
            }
        }
    }

    private void DrawRowClues(
        IImageProcessingContext ctx,
        NonogramGrid grid,
        NonogramClues clues,
        int marginTop,
        int cellSize,
        float lineHeight,
        int maxRowClueTextLength)
    {
        for (int r = 0; r < grid.Rows; r++)
        {
            var numbers = clues.RowClues[r].Where(n => n > 0).ToList();
            if (numbers.Count == 0) continue;

            string text = string.Join(" ", numbers);
            text = text.PadLeft(maxRowClueTextLength);

            float y = marginTop + r * cellSize + (cellSize - lineHeight) / 2f;
            ctx.DrawText(text, _font, Color.Black, new PointF(3, y));
        }
    }

    private void DrawColumnClues(
        IImageProcessingContext ctx,
        NonogramGrid grid,
        NonogramClues clues,
        int marginLeft,
        int marginTop,
        int cellSize,
        float charWidth,
        float lineHeight)
    {
        for (int c = 0; c < grid.Columns; c++)
        {
            var numbers = clues.ColumnClues[c].Where(n => n > 0).ToList();
            if (numbers.Count == 0) continue;

            float centerX = marginLeft + c * cellSize + cellSize / 2f;
            float bottomY = marginTop - 3;

            for (int i = numbers.Count - 1; i >= 0; i--)
            {
                string text = numbers[i].ToString();
                float textWidth = text.Length * charWidth;

                float x = centerX - textWidth / 2f;
                bottomY -= lineHeight;

                var location = new PointF(x, bottomY);
                ctx.DrawText(text, _font, Color.Black, location);
            }
        }
    }

    private int GetMaxClueValue(NonogramClues clues) => clues.RowClues
        .Concat(clues.ColumnClues)
        .SelectMany(c => c)
        .DefaultIfEmpty(0)
        .Max();
}
