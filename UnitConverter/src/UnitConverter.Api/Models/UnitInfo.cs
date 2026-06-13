namespace UnitConverter.Api.Models;

/// <summary>
/// Describes a single unit of measurement and how it relates to the
/// base unit of its category.
///
/// For "linear" categories (length, weight) the relationship is a simple
/// multiplication factor: value_in_base = value * ToBaseFactor.
///
/// Temperature does not fit a simple multiplication factor (Celsius/Fahrenheit
/// have an offset as well as a scale), so temperature conversions are handled
/// with dedicated formulas in TemperatureConverter rather than ToBaseFactor.
/// ToBaseFactor is unused for Temperature units and left at 1.
/// </summary>
public class UnitInfo
{
    /// <summary>
    /// Canonical key used to identify the unit in requests, e.g. "meter", "celsius".
    /// Comparisons are case-insensitive.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Human friendly display name, e.g. "Meter".
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Common symbol/abbreviation, e.g. "m", "°C".
    /// </summary>
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// Multiplication factor to convert a value of this unit into the
    /// category's base unit. Not used for Temperature.
    /// </summary>
    public double ToBaseFactor { get; set; } = 1.0;
}
