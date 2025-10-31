using System.IO;
using NonogramGenerator.Application.Nonogram.Services;
using NonogramGenerator.Domain.Nonogram.Models;
using Xunit;

namespace NonogramGenerator.Tests;

public class NonogramRenderingServiceTests
{
    private readonly ImageSharpNonogramRenderingService _renderer = new();

    [Fact]
    public void RenderToJpeg_ReturnsStreamAtStartAndNotEmpty()
    {
        var cells = new bool[2,3]
        {
            { true, false, true },
            { false, true, false }
        };
        var grid = new NonogramGrid(2,3,cells);
        var clues = new NonogramClues(
            new List<IReadOnlyList<int>> { new List<int>{1,1}, new List<int>{1} },
            new List<IReadOnlyList<int>> { new List<int>{1}, new List<int>{1}, new List<int>{1} }
        );
        var stream = _renderer.RenderNonogramToJpegStream(grid, clues);
        Assert.NotNull(stream);
        Assert.True(stream.CanRead);
        Assert.Equal(0, stream.Position); // Should be reset to start
        Assert.True(stream.Length > 0);
    }

    [Fact]
    public void RenderToJpeg_JpegSignature()
    {
        var cells = new bool[1,1] { { true } };
        var grid = new NonogramGrid(1,1,cells);
        var clues = new NonogramClues(
            new List<IReadOnlyList<int>> { new List<int>{1} },
            new List<IReadOnlyList<int>> { new List<int>{1} }
        );
        var stream = _renderer.RenderNonogramToJpegStream(grid, clues);
        var header = new byte[3];
        stream.Read(header,0,3);
        // JPEG starts with 0xFF 0xD8 0xFF
        Assert.Equal(new byte[]{0xFF,0xD8,0xFF}, header);
    }
}
