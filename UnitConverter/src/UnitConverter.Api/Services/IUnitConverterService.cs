using UnitConverter.Api.Models;

namespace UnitConverter.Api.Services;

/// <summary>
/// Provides unit conversion logic and access to the supported unit catalog.
/// </summary>
public interface IUnitConverterService
{
    /// <summary>
    /// Converts a value from one unit to another within the given category.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Thrown when the category or either unit is not recognized.
    /// </exception>
    double Convert(ConversionCategory category, string fromUnit, string toUnit, double value);

    /// <summary>
    /// Returns all supported categories and the units available within each.
    /// </summary>
    IReadOnlyDictionary<ConversionCategory, IReadOnlyList<UnitInfo>> GetSupportedUnits();

    /// <summary>
    /// Tries to parse a category name (case-insensitive) into a ConversionCategory.
    /// </summary>
    bool TryParseCategory(string category, out ConversionCategory result);
}
