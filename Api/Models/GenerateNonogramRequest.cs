namespace NonogramGenerator.Api.Models;

/// <summary>
/// Request model for generating a nonogram from an image
/// </summary>
public class GenerateNonogramRequest
{
    /// <summary>
    /// Number of rows in the nonogram grid
    /// </summary>
    public int Rows { get; set; }

    /// <summary>
    /// Number of columns in the nonogram grid
    /// </summary>
    public int Columns { get; set; }

    /// <summary>
    /// Image file to convert to a nonogram
    /// </summary>
    public IFormFile? ImageFile { get; set; }
}
