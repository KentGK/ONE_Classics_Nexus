using System;
using ONE_Classics_Nexus.Domain.Constants;

namespace ONE_Classics_Nexus.Domain.Entities;

public sealed class Vehicle
{
    public const string DefaultVehicleStatus = VehicleStatuses.Active;
    public Guid VehicleId { get; set; }
    public Guid? VehicleTypeId { get; set; }
    public string? Vin { get; set; }
    public string? ChassisNumber { get; set; }
    public string? BodyNumber { get; set; }
    public string? EngineNumber { get; set; }
    public int Year { get; set; }
    public string Make { get; set; } = string.Empty;
    public string? Marque { get; set; }
    public string Model { get; set; } = string.Empty;
    public string? SeriesName { get; set; }
    public string? Trim { get; set; }
    public string? BodyStyle { get; set; }
    public string? Engine { get; set; }
    public string? Transmission { get; set; }
    public string? Drivetrain { get; set; }
    public int? Mileage { get; set; }
    public string? OdometerUnit { get; set; }
    public string? OdometerStatus { get; set; }
    public string? ExteriorColor { get; set; }
    public string? InteriorColor { get; set; }
    public string? TitleStatus { get; set; }
    public string? AuthenticityProfile { get; set; }
    public string? OriginalityProfile { get; set; }
    public string? RestorationLevel { get; set; }
    public string? DocumentationLevel { get; set; }
    public decimal? OverallConditionScore { get; set; }
    public bool HasRedFlags { get; set; }
    public string VehicleStatus { get; set; } = VehicleStatuses.Active;
    public long RowVersion { get; set; }
    public string? Notes { get; set; }
    public string? OwnershipNotes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    /// <summary>
    /// Creates a vehicle with its full identity, condition, and ownership details.
    /// </summary>
    public static Vehicle Create(
        Guid? vehicleTypeId,
        string? vin,
        int year,
        string make,
        string? marque,
        string model,
        string? trim,
        string? seriesName,
        string? bodyStyle,
        string? chassisNumber,
        string? bodyNumber,
        string? engineNumber,
        string? engine,
        string? transmission,
        string? drivetrain,
        int? mileage,
        string? odometerUnit,
        string? odometerStatus,
        string? exteriorColor,
        string? interiorColor,
        string? titleStatus,
        string? authenticityProfile,
        string? originalityProfile,
        string? restorationLevel,
        string? documentationLevel,
        decimal? overallConditionScore,
        bool hasRedFlags,
        string? notes,
        string? ownershipNotes,
        DateTime? nowUtc = null)
    {
        if (year < 1886 || year > 2100)
            throw new ArgumentOutOfRangeException(nameof(year));

        if (string.IsNullOrWhiteSpace(make))
            throw new ArgumentException("Make is required.", nameof(make));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model is required.", nameof(model));

        if (mileage < 0)
            throw new ArgumentOutOfRangeException(nameof(mileage));

        var normalizedUnit = NormalizeAllowed(odometerUnit, OdometerUnits.Normalize, nameof(odometerUnit));

        var normalizedStatus = NormalizeAllowed(odometerStatus, OdometerStatuses.Normalize, nameof(odometerStatus));
        var normalizedTitle = NormalizeAllowed(titleStatus, TitleStatuses.Normalize, nameof(titleStatus));
        var normalizedAuthenticity = NormalizeAllowed(authenticityProfile, AuthenticityProfiles.Normalize, nameof(authenticityProfile));
        var normalizedOriginality = NormalizeAllowed(originalityProfile, OriginalityProfiles.Normalize, nameof(originalityProfile));
        var normalizedRestoration = NormalizeAllowed(restorationLevel, RestorationLevels.Normalize, nameof(restorationLevel));
        var normalizedDocumentation = NormalizeAllowed(documentationLevel, DocumentationLevels.Normalize, nameof(documentationLevel));
        var timestamp = nowUtc ?? DateTime.UtcNow;

        return new Vehicle
        {
            VehicleId = Guid.NewGuid(),
            VehicleTypeId = vehicleTypeId,
            Vin = Normalize(vin),
            Year = year,
            Make = make.Trim(),
            Marque = Normalize(marque),
            Model = model.Trim(),
            Trim = Normalize(trim),
            SeriesName = Normalize(seriesName),
            BodyStyle = Normalize(bodyStyle),
            ChassisNumber = Normalize(chassisNumber),
            BodyNumber = Normalize(bodyNumber),
            EngineNumber = Normalize(engineNumber),
            Engine = Normalize(engine),
            Transmission = Normalize(transmission),
            Drivetrain = Normalize(drivetrain),
            Mileage = mileage,
            OdometerUnit = normalizedUnit,
            OdometerStatus = normalizedStatus,
            ExteriorColor = Normalize(exteriorColor),
            InteriorColor = Normalize(interiorColor),
            TitleStatus = normalizedTitle,
            AuthenticityProfile = normalizedAuthenticity,
            OriginalityProfile = normalizedOriginality,
            RestorationLevel = normalizedRestoration,
            DocumentationLevel = normalizedDocumentation,
            OverallConditionScore = overallConditionScore,
            HasRedFlags = hasRedFlags,
            Notes = Normalize(notes),
            OwnershipNotes = Normalize(ownershipNotes),
            RowVersion = 1,
            CreatedAtUtc = timestamp,
            UpdatedAtUtc = timestamp
        };
    }

    public static Vehicle Create(
        string? vin,
        int year,
        string make,
        string model,
        string? trim = null,
        string? bodyStyle = null,
        string? engine = null,
        string? transmission = null,
        string? drivetrain = null,
        string? titleStatus = null)
    {
        if (year < 1886 || year > DateTime.UtcNow.Year + 1)
            throw new ArgumentOutOfRangeException(nameof(year), "Year is out of valid range.");

        if (string.IsNullOrWhiteSpace(make))
            throw new ArgumentException("Make is required.", nameof(make));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model is required.", nameof(model));

        return Create(null, vin, year, make, null, model, trim, null, bodyStyle,
            null, null, null, engine, transmission, drivetrain, null, null, null,
            null, null, titleStatus, null, null, null, null, null, false, null, null, null);
    }

    public static Vehicle Rehydrate(
        Guid vehicleId,
        Guid? vehicleTypeId,
        string? vin,
        int year,
        string make,
        string? marque,
        string model,
        string? trim,
        string? seriesName,
        string? bodyStyle,
        string? chassisNumber,
        string? bodyNumber,
        string? engineNumber,
        string? engine,
        string? transmission,
        string? drivetrain,
        int? mileage,
        string? odometerUnit,
        string? odometerStatus,
        string? exteriorColor,
        string? interiorColor,
        string? titleStatus,
        string? authenticityProfile,
        string? originalityProfile,
        string? restorationLevel,
        string? documentationLevel,
        decimal? overallConditionScore,
        bool hasRedFlags,
        string? notes,
        string? ownershipNotes,
        string vehicleStatus,
        long rowVersion,
        DateTime createdAtUtc,
        DateTime updatedAtUtc)
    {
        return new Vehicle
        {
            VehicleId = vehicleId,
            VehicleTypeId = vehicleTypeId,
            Vin = vin,
            Year = year,
            Make = make,
            Marque = marque,
            Model = model,
            Trim = trim,
            SeriesName = seriesName,
            BodyStyle = bodyStyle,
            ChassisNumber = chassisNumber,
            BodyNumber = bodyNumber,
            EngineNumber = engineNumber,
            Engine = engine,
            Transmission = transmission,
            Drivetrain = drivetrain,
            Mileage = mileage,
            OdometerUnit = odometerUnit,
            OdometerStatus = odometerStatus,
            ExteriorColor = exteriorColor,
            InteriorColor = interiorColor,
            TitleStatus = titleStatus,
            AuthenticityProfile = authenticityProfile,
            OriginalityProfile = originalityProfile,
            RestorationLevel = restorationLevel,
            DocumentationLevel = documentationLevel,
            OverallConditionScore = overallConditionScore,
            HasRedFlags = hasRedFlags,
            Notes = notes,
            OwnershipNotes = ownershipNotes,
            VehicleStatus = VehicleStatuses.Normalize(vehicleStatus) ?? VehicleStatuses.Active,
            RowVersion = rowVersion,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = updatedAtUtc
        };
    }

    public void ChangeStatus(string status, DateTime? nowUtc = null)
    {
        VehicleStatus = VehicleStatuses.Normalize(status)
            ?? throw new ArgumentException("Unsupported vehicle status.", nameof(status));
        UpdatedAtUtc = nowUtc ?? DateTime.UtcNow;
        RowVersion++;
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string? NormalizeAllowed(string? value, Func<string?, string?> normalize, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return normalize(value) ?? throw new ArgumentException("Unsupported value.", parameterName);
    }
    public void UpdateConditionSummary(decimal? overallConditionScore, bool hasRedFlags, DateTime? nowUtc = null)
    {
        OverallConditionScore = overallConditionScore;
        HasRedFlags = hasRedFlags;
        UpdatedAtUtc = nowUtc ?? DateTime.UtcNow;
    }
}
