using UnitConverter.Api.Models;

namespace UnitConverter.Api.Services;

/// <summary>
/// In-memory implementation of <see cref="IUnitConverterService"/>.
///
/// Units and conversion factors are hardcoded for this version of the project,
/// as allowed by the requirements. For length and weight, conversions go
/// through a base unit (meter / kilogram) using simple multiplication factors.
/// Temperature is handled separately because Celsius/Fahrenheit/Kelvin involve
/// offsets, not just scaling.
///
/// If this needs to support hundreds of units in the future, this catalog
/// should move to a database or configuration file, and this service would
/// load it from there instead. The public interface (IUnitConverterService)
/// would not need to change.
/// </summary>
public class UnitConverterService : IUnitConverterService
{
    private readonly Dictionary<ConversionCategory, List<UnitInfo>> _units;

    public UnitConverterService()
    {
        _units = new Dictionary<ConversionCategory, List<UnitInfo>>
        {
            [ConversionCategory.Length] = new()
            {
                // Base unit: meter
                new UnitInfo { Key = "meter", DisplayName = "Meter", Symbol = "m", ToBaseFactor = 1.0 },
                new UnitInfo { Key = "kilometer", DisplayName = "Kilometer", Symbol = "km", ToBaseFactor = 1000.0 },
                new UnitInfo { Key = "centimeter", DisplayName = "Centimeter", Symbol = "cm", ToBaseFactor = 0.01 },
                new UnitInfo { Key = "millimeter", DisplayName = "Millimeter", Symbol = "mm", ToBaseFactor = 0.001 },
                new UnitInfo { Key = "mile", DisplayName = "Mile", Symbol = "mi", ToBaseFactor = 1609.344 },
                new UnitInfo { Key = "yard", DisplayName = "Yard", Symbol = "yd", ToBaseFactor = 0.9144 },
                new UnitInfo { Key = "foot", DisplayName = "Foot", Symbol = "ft", ToBaseFactor = 0.3048 },
                new UnitInfo { Key = "inch", DisplayName = "Inch", Symbol = "in", ToBaseFactor = 0.0254 },
            },

            [ConversionCategory.Weight] = new()
            {
                // Base unit: kilogram
                new UnitInfo { Key = "kilogram", DisplayName = "Kilogram", Symbol = "kg", ToBaseFactor = 1.0 },
                new UnitInfo { Key = "gram", DisplayName = "Gram", Symbol = "g", ToBaseFactor = 0.001 },
                new UnitInfo { Key = "milligram", DisplayName = "Milligram", Symbol = "mg", ToBaseFactor = 0.000001 },
                new UnitInfo { Key = "pound", DisplayName = "Pound", Symbol = "lb", ToBaseFactor = 0.45359237 },
                new UnitInfo { Key = "ounce", DisplayName = "Ounce", Symbol = "oz", ToBaseFactor = 0.028349523125 },
                new UnitInfo { Key = "tonne", DisplayName = "Tonne (metric)", Symbol = "t", ToBaseFactor = 1000.0 },
            },

            [ConversionCategory.Temperature] = new()
            {
                // ToBaseFactor unused for temperature - conversions use formulas below.
                new UnitInfo { Key = "celsius", DisplayName = "Celsius", Symbol = "°C" },
                new UnitInfo { Key = "fahrenheit", DisplayName = "Fahrenheit", Symbol = "°F" },
                new UnitInfo { Key = "kelvin", DisplayName = "Kelvin", Symbol = "K" },
            },
        };
    }

    public bool TryParseCategory(string category, out ConversionCategory result)
    {
        return Enum.TryParse(category, ignoreCase: true, out result)
               && Enum.IsDefined(typeof(ConversionCategory), result);
    }

    public IReadOnlyDictionary<ConversionCategory, IReadOnlyList<UnitInfo>> GetSupportedUnits()
    {
        return _units.ToDictionary(
            kvp => kvp.Key,
            kvp => (IReadOnlyList<UnitInfo>)kvp.Value);
    }

    public double Convert(ConversionCategory category, string fromUnit, string toUnit, double value)
    {
        if (!_units.TryGetValue(category, out var unitsInCategory))
        {
            throw new ArgumentException($"Unsupported category: {category}", nameof(category));
        }

        var from = FindUnit(unitsInCategory, fromUnit, nameof(fromUnit));
        var to = FindUnit(unitsInCategory, toUnit, nameof(toUnit));

        return category switch
        {
            ConversionCategory.Temperature => ConvertTemperature(from.Key, to.Key, value),
            _ => ConvertLinear(from, to, value)
        };
    }

    /// <summary>
    /// Converts a value between two units using a shared base unit:
    /// value -> base units -> target unit.
    /// </summary>
    private static double ConvertLinear(UnitInfo from, UnitInfo to, double value)
    {
        var valueInBaseUnit = value * from.ToBaseFactor;
        return valueInBaseUnit / to.ToBaseFactor;
    }

    /// <summary>
    /// Converts a temperature value between Celsius, Fahrenheit and Kelvin.
    /// All conversions go via Celsius as an intermediate step.
    /// </summary>
    private static double ConvertTemperature(string fromKey, string toKey, double value)
    {
        var celsius = fromKey switch
        {
            "celsius" => value,
            "fahrenheit" => (value - 32.0) * 5.0 / 9.0,
            "kelvin" => value - 273.15,
            _ => throw new ArgumentException($"Unsupported temperature unit: {fromKey}")
        };

        return toKey switch
        {
            "celsius" => celsius,
            "fahrenheit" => celsius * 9.0 / 5.0 + 32.0,
            "kelvin" => celsius + 273.15,
            _ => throw new ArgumentException($"Unsupported temperature unit: {toKey}")
        };
    }

    private static UnitInfo FindUnit(List<UnitInfo> units, string key, string paramName)
    {
        var match = units.FirstOrDefault(u => string.Equals(u.Key, key, StringComparison.OrdinalIgnoreCase));
        if (match is null)
        {
            throw new ArgumentException($"Unknown unit: '{key}'", paramName);
        }

        return match;
    }
}
