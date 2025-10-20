using System.IO;
using NonogramGenerator.Infrastructure.Nonogram;
using Xunit;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using NonogramGenerator.Domain.Nonogram.Services;

namespace NonogramGenerator.Tests;

public class NonogramGeneratorGeneratorTests
{
    private readonly INonogramGenerator _generator = new ImageSharpNonogramGenerator();

    [Fact]
    public void Generate_BlackImage_AllCellsFilled()
    {
        int rows = 5;
        int cols = 4;
        using var img = new Image<Rgba32>(cols, rows, Color.Black);
        using var ms = new MemoryStream();
        img.SaveAsPng(ms);
        ms.Position = 0;

        var (grid, clues) = _generator.Generate(ms, rows, cols);
        
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                Assert.True(grid.Cells[r, c], $"Cell [{r},{c}] should be filled");
        
        Assert.All(clues.RowClues, rc => Assert.Single(rc, cols));
        Assert.All(clues.ColumnClues, cc => Assert.Single(cc, rows));
    }

    [Fact]
    public void Generate_WhiteImage_NoCellsFilled()
    {
        int rows = 3;
        int cols = 3;
        using var img = new Image<Rgba32>(cols, rows, Color.White);
        using var ms = new MemoryStream();
        img.SaveAsPng(ms);
        ms.Position = 0;

        var (grid, clues) = _generator.Generate(ms, rows, cols);
        
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                Assert.False(grid.Cells[r, c], $"Cell [{r},{c}] should be empty");
        
        Assert.All(clues.RowClues, rc => Assert.Single(rc, 0));
        Assert.All(clues.ColumnClues, cc => Assert.Single(cc, 0));
    }

    [Fact]
    public void Generate_SimplePattern_CorrectClues()
    {
        // Create simple 3x3 pattern that's easier to verify
        // Row 0: black black black
        // Row 1: black white black  
        // Row 2: white white white
        int rows = 3;
        int cols = 3;
        using var img = new Image<Rgba32>(cols, rows);
        
        // Fill pattern directly without PNG encoding
        img[0, 0] = Color.Black; img[1, 0] = Color.Black; img[2, 0] = Color.Black;
        img[0, 1] = Color.Black; img[1, 1] = Color.White; img[2, 1] = Color.Black;
        img[0, 2] = Color.White; img[1, 2] = Color.White; img[2, 2] = Color.White;
        
        using var ms = new MemoryStream();
        img.SaveAsBmp(ms); // BMP is lossless
        ms.Position = 0;

        var (grid, clues) = _generator.Generate(ms, rows, cols);

        // Verify row clues
        Assert.Equal(new[] { 3 }, clues.RowClues[0]);
        Assert.Equal(new[] { 1, 1 }, clues.RowClues[1]);
        Assert.Equal(new[] { 0 }, clues.RowClues[2]);

        // Verify column clues
        Assert.Equal(new[] { 2 }, clues.ColumnClues[0]); // col0: rows 0,1 black
        Assert.Equal(new[] { 1 }, clues.ColumnClues[1]); // col1: row 0 black only
        Assert.Equal(new[] { 2 }, clues.ColumnClues[2]); // col2: rows 0,1 black
    }
}
