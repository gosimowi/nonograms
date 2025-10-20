namespace NonogramGenerator.Domain.Nonogram.Models;

/// <summary>
/// Configuration options for nonogram generation
/// </summary>
public class NonogramGenerationOptions
{
    /// <summary>
    /// Contrast multiplier (1.0 = no change, >1.0 = more contrast)
    /// </summary>
    public float Contrast { get; set; } = 1.5f;

    /// <summary>
    /// Threshold for binary conversion (0.0 to 1.0, default 0.5)
    /// Lower values = more black pixels
    /// </summary>
    public float Threshold { get; set; } = 0.5f;

    /// <summary>
    /// Whether to apply edge detection before conversion
    /// </summary>
    public bool UseEdgeDetection { get; set; } = false;

    /// <summary>
    /// Brightness adjustment (-1.0 to 1.0, default 0.0)
    /// </summary>
    public float Brightness { get; set; } = 0.0f;
}
