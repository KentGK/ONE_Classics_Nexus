namespace ONE_Classics_Nexus.Application.Requests;

public sealed class UpdateVehicleRequest
{
    public string Vin { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Trim { get; set; }
    public string? SeriesName { get; set; }
    public string? BodyStyle { get; set; }
    public string? Drivetrain { get; set; }
    public string? Engine { get; set; }
    public string? Transmission { get; set; }
    public int? Mileage { get; set; }
    public string OdometerUnit { get; set; } = string.Empty;
    public string? ExteriorColor { get; set; }
    public string? InteriorColor { get; set; }
    public string? TitleStatus { get; set; }
    public string? AuthenticityProfile { get; set; }
    public string? RestorationLevel { get; set; }
    public string? OwnershipNotes { get; set; }
    public string? Notes { get; set; }
}