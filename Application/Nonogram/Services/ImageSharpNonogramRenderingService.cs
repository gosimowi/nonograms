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
        // Try to find a monospace font, fallback to first available
        var fontFamily = SystemFonts.Collection.Families
            .FirstOrDefault(f => f.Name.Contains("Mono") || f.Name.Contains("Courier") || f.Name.Contains("Consolas"));
        
        if (fontFamily == null)
        {
            fontFamily = SystemFonts.Collection.Families.First();
        }
        
        _font = fontFamily.CreateFont(12);
    }

    public Stream RenderToJpeg(NonogramGrid grid, NonogramClues clues)
    {
        // Calculate dynamic cell size based on maximum clue value
        int maxClueValue = clues.RowClues
            .Concat(clues.ColumnClues)
            .SelectMany(c => c)
            .DefaultIfEmpty(0)
            .Max();
        
        // Base cell size is 20, increase by 5 for each digit beyond 1
        int digitCount = maxClueValue.ToString().Length;
        int cellSize = 20 + (digitCount - 1) * 5;
        
        // Minimum 20, maximum 40 for very large numbers
        cellSize = Math.Max(20, Math.Min(40, cellSize));
        
        // Calculate maximum clue sizes to determine margins
        int maxRowClueCount = clues.RowClues.Max(rc => rc.Count(n => n > 0)); // Skip zeros
        int maxColClueCount = clues.ColumnClues.Max(cc => cc.Count(n => n > 0)); // Skip zeros
        
        // With monospace font, each digit has same width
        float charWidth = _font.Size * 0.6f;
        float lineHeight = _font.Size * 1.2f;
        
        // Calculate maximum text length for row clues
        int maxRowClueTextLength = clues.RowClues
            .Select(rc => string.Join(" ", rc.Where(n => n > 0)))
            .Max(s => s.Length);
        
        int marginLeft = (int)(maxRowClueTextLength * charWidth) + 5;
        int marginTop = (int)(maxColClueCount * lineHeight) + 10;

        int width = marginLeft + grid.Columns * cellSize + 5;
        int height = marginTop + grid.Rows * cellSize + 5;

        using var image = new Image<Rgba32>(width, height, Color.White);
        image.Mutate(ctx =>
        {
            // Draw grid
            for (int r = 0; r <= grid.Rows; r++)
            {
                int y = marginTop + r * cellSize;
                int thickness = r % 5 == 0 ? 3 : 1;
                ctx.Fill(Color.Black, new RectangleF(marginLeft, y - thickness / 2f, grid.Columns * cellSize, thickness));
            }
            for (int c = 0; c <= grid.Columns; c++)
            {
                int x = marginLeft + c * cellSize;
                int thickness = c % 5 == 0 ? 3 : 1;
                ctx.Fill(Color.Black, new RectangleF(x - thickness / 2f, marginTop, thickness, grid.Rows * cellSize));
            }
            
            // Fill cells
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

            // Draw row clues (left side) - right-aligned using monospace font, skip zeros
            for (int r = 0; r < grid.Rows; r++)
            {
                var numbers = clues.RowClues[r].Where(n => n > 0).ToList();
                if (numbers.Count == 0) continue;
                
                string text = string.Join(" ", numbers);
                text = text.PadLeft(maxRowClueTextLength);
                
                float x = 3;
                float y = marginTop + r * cellSize + (cellSize - lineHeight) / 2f;
                ctx.DrawText(text, _font, Color.Black, new PointF(x, y));
            }

            // Draw column clues (top) - bottom aligned to grid edge, centered horizontally, skip zeros
            for (int c = 0; c < grid.Columns; c++)
            {
                var numbers = clues.ColumnClues[c].Where(n => n > 0).ToList();
                if (numbers.Count == 0) continue;
                
                float centerX = marginLeft + c * cellSize + cellSize / 2f;
                float bottomY = marginTop - 3;
                
                // Draw numbers from bottom to top (reversed order)
                for (int i = numbers.Count - 1; i >= 0; i--)
                {
                    string text = numbers[i].ToString();
                    float textWidth = text.Length * charWidth;
                    float x = centerX - textWidth / 2f;
                    bottomY -= lineHeight;
                    ctx.DrawText(text, _font, Color.Black, new PointF(x, bottomY));
                }
            }
        });
        
        var ms = new MemoryStream();
        image.SaveAsJpeg(ms);
        ms.Position = 0;
        return ms;
    }
}
