using System.Linq;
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
        var family = SystemFonts.Collection.Families.First();
        _font = family.CreateFont(14);
    }

    public Stream RenderToJpeg(NonogramGrid grid, NonogramClues clues)
    {
        int cellSize = 20;
        int marginLeft = 80;
        int marginTop = 80;

        int width = marginLeft + grid.Columns * cellSize;
        int height = marginTop + grid.Rows * cellSize;

        using var image = new Image<Rgba32>(width, height, Color.White);
        image.Mutate(ctx =>
        {
            for (int r = 0; r <= grid.Rows; r++)
            {
                int y = marginTop + r * cellSize;
                int thickness = r % 5 == 0 ? 2 : 1;
                ctx.Fill(Color.Black, new RectangleF(marginLeft, y - thickness / 2f, grid.Columns * cellSize, thickness));
            }
            for (int c = 0; c <= grid.Columns; c++)
            {
                int x = marginLeft + c * cellSize;
                int thickness = c % 5 == 0 ? 2 : 1;
                ctx.Fill(Color.Black, new RectangleF(x - thickness / 2f, marginTop, thickness, grid.Rows * cellSize));
            }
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
            float approximateCharWidth = _font.Size * 0.6f;
            float approximateLineHeight = _font.Size * 1.2f;
            for (int r = 0; r < grid.Rows; r++)
            {
                var numbers = clues.RowClues[r];
                string text = string.Join(" ", numbers);
                float textWidth = text.Length * approximateCharWidth;
                float textHeight = approximateLineHeight;
                float x = marginLeft - 6 - textWidth;
                float y = marginTop + r * cellSize + (cellSize - textHeight) / 2f;
                ctx.DrawText(text, _font, Color.Black, new PointF(x, y));
            }
            for (int c = 0; c < grid.Columns; c++)
            {
                var numbers = clues.ColumnClues[c];
                int count = numbers.Count;
                float totalHeight = count * approximateLineHeight + (count - 1) * 2;
                float startY = marginTop - 6 - totalHeight;
                float centerX = marginLeft + c * cellSize + cellSize / 2f;
                for (int i = 0; i < count; i++)
                {
                    string text = numbers[i].ToString();
                    float textWidth = text.Length * approximateCharWidth;
                    float x = centerX - textWidth / 2f;
                    float y = startY + i * (approximateLineHeight + 2);
                    ctx.DrawText(text, _font, Color.Black, new PointF(x, y));
                }
            }
        });
        var ms = new MemoryStream();
        image.SaveAsJpeg(ms);
        ms.Position = 0;
        return ms;
    }
}
