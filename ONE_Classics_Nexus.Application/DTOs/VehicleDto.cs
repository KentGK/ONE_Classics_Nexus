namespace ONE_Classics_Nexus.Application.DTOs;

public sealed record VehicleDto(
    Guid VehicleId,
    string? Vin,
    int Year,
    string Make,
    string Model,
    string? Trim,
    string? SeriesName,
    string? BodyStyle,
    string? Drivetrain,
    string? Engine,
    string? Transmission,
    int? Mileage,
    string? OdometerUnit,
    string? ExteriorColor,
    string? InteriorColor,
    string? TitleStatus,
    DateTime CreatedAtUtc)
{
    public Guid? VehicleTypeId { get; init; }
    public string? ChassisNumber { get; init; }
    public string? BodyNumber { get; init; }
    public string? EngineNumber { get; init; }
    public string? Marque { get; init; }
    public string? SeriesName { get; init; }
    public int? Mileage { get; init; }
    public string? OdometerUnit { get; init; }
    public string? OdometerStatus { get; init; }
    public string? ExteriorColor { get; init; }
    public string? InteriorColor { get; init; }
    public string? AuthenticityProfile { get; init; }
    public string? OriginalityProfile { get; init; }
    public string? RestorationLevel { get; init; }
    public string? DocumentationLevel { get; init; }
    public decimal? OverallConditionScore { get; init; }
    public bool HasRedFlags { get; init; }
    public string? Notes { get; init; }
    public string? OwnershipNotes { get; init; }
    public string VehicleStatus { get; init; } = string.Empty;
    public long RowVersion { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
}
