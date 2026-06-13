# Unit Conversion API

A simple ASP.NET Core Web API for converting numeric values between units of
**length**, **temperature**, and **weight/mass**.

## Solution Structure

```
UnitConverter.sln
src/
  UnitConverter.Api/
    Controllers/
      ConversionsController.cs   # HTTP endpoints
    Models/
      ConversionCategory.cs      # Length / Temperature / Weight
      ConversionRequest.cs       # Request DTO
      ConversionResponse.cs      # Response DTO
      UnitInfo.cs                # Describes a single unit
    Services/
      IUnitConverterService.cs   # Conversion logic interface
      UnitConverterService.cs    # Hardcoded unit catalog + conversion logic
    Program.cs
    appsettings.json
tests/
  UnitConverter.Api.Tests/
    UnitConverterServiceTests.cs # Unit tests for conversion logic
```

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download) (or .NET 8 SDK — adjust `TargetFramework` in the `.csproj` files to `net8.0` if that's what you have installed)

## Running locally

From the repository root:

```bash
cd src/UnitConverter.Api
dotnet run
```

The API will start on `http://localhost:5000` (and `https://localhost:5001`
if using the `https` launch profile). Open a browser at:

```
http://localhost:5000/swagger
```

to view and try out the API using the interactive Swagger UI.

## Running the tests

From the repository root:

```bash
dotnet test
```

## API Usage

### Convert a value

```
POST /api/v1/conversions
Content-Type: application/json

{
  "category": "Length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "value": 10
}
```

Response:

```json
{
  "category": "Length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "inputValue": 10,
  "convertedValue": 32.8084
}
```

Supported categories: `Length`, `Temperature`, `Weight` (case-insensitive).

### List supported units

```
GET /api/v1/conversions/units
```

Returns every category with the unit keys, display names, and symbols
available for that category. Use the `key` values from this response as
`fromUnit` / `toUnit` in the convert endpoint.

### Example unit keys

| Category    | Units                                                            |
|-------------|-------------------------------------------------------------------|
| Length      | meter, kilometer, centimeter, millimeter, mile, yard, foot, inch |
| Weight      | kilogram, gram, milligram, pound, ounce, tonne                   |
| Temperature | celsius, fahrenheit, kelvin                                       |

## Design Decisions & Trade-offs

- **Hardcoded unit catalog**: As permitted by the brief, all units and
  conversion factors live in `UnitConverterService` as in-memory data. This
  keeps the solution simple and easy to review for this exercise.

- **Base-unit conversion strategy**: For length and weight, each unit stores
  a `ToBaseFactor` relative to a category base unit (meter, kilogram).
  Converting A → B is done as A → base → B. This means adding a new unit only
  requires one factor, not a factor per unit pair — important if the catalog
  grows to "hundreds of units" as mentioned in the brief.

- **Temperature is a special case**: Celsius/Fahrenheit/Kelvin conversions
  involve offsets, not just multiplication, so they can't use the same
  `ToBaseFactor` approach. These are handled with explicit formulas via
  Celsius as an intermediate step.

- **Service interface (`IUnitConverterService`)**: The controller depends on
  an interface rather than the concrete class. If the catalog needs to move
  to a database or config file later (to support hundreds of units), only
  the implementation changes — the controller and API contract stay the same.

- **Single conversion endpoint**: Rather than one endpoint per category
  (e.g. `/length/convert`, `/weight/convert`), a single
  `POST /api/v1/conversions` endpoint takes a `category` field. This keeps
  the API surface small and consistent as more categories are added.

- **Validation**: Unknown categories or unit keys return `400 Bad Request`
  with a descriptive message via `ProblemDetails`, rather than throwing
  unhandled exceptions.

- **Not included (out of scope for this exercise)**: persistence/database,
  authentication, rate limiting, and a UI. These would be natural next steps
  for a production system but weren't required for this challenge.
