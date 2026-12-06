using System;

namespace ONE_Classics_Nexus.WinForms.DTOs.Vehicles
{
    public sealed class VehicleResponseDtoUi
    {
        public Guid VehicleId { get; set; }
        public required string Vin { get; set; }
        public int Year { get; set; }
        public required string Make { get; set; }
        public required string Model { get; set; }
        public string? Trim { get; set; }
        public string? SeriesName { get; set; }
        public string? BodyStyle { get; set; }
        public string? Engine { get; set; }
        public string? Transmission { get; set; }
        public string? Drivetrain { get; set; }
        public int? Mileage { get; set; }
        public string? OdometerUnit { get; set; }
        public string? ExteriorColor { get; set; }
        public string? InteriorColor { get; set; }
        public string? TitleStatus { get; set; }
        public string? AuthenticityProfile { get; set; }
        public string? RestorationLevel { get; set; }
        public string? OwnershipNotes { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
    }
}