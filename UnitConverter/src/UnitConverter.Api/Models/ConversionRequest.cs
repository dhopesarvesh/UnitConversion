using System.ComponentModel.DataAnnotations;

namespace UnitConverter.Api.Models;

/// <summary>
/// Request body for a unit conversion.
/// </summary>
public class ConversionRequest
{
    /// <summary>
    /// The conversion category, e.g. "Length", "Temperature", "Weight".
    /// </summary>
    [Required]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// The unit the input value is currently expressed in (e.g. "meter").
    /// </summary>
    [Required]
    public string FromUnit { get; set; } = string.Empty;

    /// <summary>
    /// The unit the value should be converted to (e.g. "foot").
    /// </summary>
    [Required]
    public string ToUnit { get; set; } = string.Empty;

    /// <summary>
    /// The numeric value to convert.
    /// </summary>
    [Required]
    public double Value { get; set; }
}
