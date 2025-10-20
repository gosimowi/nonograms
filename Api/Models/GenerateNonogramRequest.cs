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

    /// <summary>
    /// Contrast adjustment (1.0 = no change, higher = more contrast)
    /// </summary>
    public float Contrast { get; set; } = 1.5f;

    /// <summary>
    /// Binary threshold (0.0 to 1.0, default 0.5). Lower = more black pixels
    /// </summary>
    public float Threshold { get; set; } = 0.5f;

    /// <summary>
    /// Brightness adjustment (-1.0 to 1.0, default 0.0)
    /// </summary>
    public float Brightness { get; set; } = 0.0f;

    /// <summary>
    /// Whether to apply edge detection (useful for photos)
    /// </summary>
    public bool UseEdgeDetection { get; set; } = false;
}
