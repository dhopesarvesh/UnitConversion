using Microsoft.AspNetCore.Mvc;
using UnitConverter.Api.Models;
using UnitConverter.Api.Services;

namespace UnitConverter.Api.Controllers;

[ApiController]
[Route("api/v1/conversions")]
public class ConversionsController : ControllerBase
{
    private readonly IUnitConverterService _converterService;

    public ConversionsController(IUnitConverterService converterService)
    {
        _converterService = converterService;
    }

    /// <summary>
    /// Converts a numeric value from one unit to another within a given category.
    /// </summary>
    /// <remarks>
    /// Example request body:
    /// {
    ///   "category": "Length",
    ///   "fromUnit": "meter",
    ///   "toUnit": "foot",
    ///   "value": 10
    /// }
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConversionRequest request)
    {
        if (!_converterService.TryParseCategory(request.Category, out var category))
        {
            return Problem(
                detail: $"Unknown category '{request.Category}'. Supported categories: " +
                        string.Join(", ", Enum.GetNames(typeof(ConversionCategory))),
                statusCode: StatusCodes.Status400BadRequest);
        }

        try
        {
            var result = _converterService.Convert(category, request.FromUnit, request.ToUnit, request.Value);

            var response = new ConversionResponse
            {
                Category = category.ToString(),
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                InputValue = request.Value,
                ConvertedValue = result
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    /// <summary>
    /// Returns all supported conversion categories and the units available in each.
    /// </summary>
    [HttpGet("units")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetSupportedUnits()
    {
        var units = _converterService.GetSupportedUnits()
            .ToDictionary(
                kvp => kvp.Key.ToString(),
                kvp => kvp.Value.Select(u => new
                {
                    key = u.Key,
                    displayName = u.DisplayName,
                    symbol = u.Symbol
                }));

        return Ok(units);
    }
}
