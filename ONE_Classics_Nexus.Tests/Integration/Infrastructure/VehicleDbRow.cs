namespace ONE_Classics_Nexus.Tests.Integration.Infrastructure;

public sealed class VehicleDbRow
{
    public Guid Vehicle_Id { get; set; }
    public Guid? Vehicle_Type_Id { get; set; }
    public string? Vin { get; set; }
    public string? Chassis_Number { get; set; }
    public string? Body_Number { get; set; }
    public string? Engine_Number { get; set; }
    public int Year { get; set; }
    public string Make { get; set; } = default!;
    public string? Marque { get; set; }
    public string Model { get; set; } = default!;
    public string? Trim { get; set; }
    public string? Series_Name { get; set; }
    public string? Body_Style { get; set; }
    public string? Engine { get; set; }
    public string? Transmission { get; set; }
    public string? Drivetrain { get; set; }
    public int? Mileage { get; set; }
    public string? Odometer_Unit { get; set; }
    public string? Odometer_Status { get; set; }
    public string? Exterior_Color { get; set; }
    public string? Interior_Color { get; set; }
    public string? Title_Status { get; set; }
    public string? Authenticity_Profile { get; set; }
    public string? Originality_Profile { get; set; }
    public string? Restoration_Level { get; set; }
    public string? Documentation_Level { get; set; }
    public decimal? Overall_Condition_Score { get; set; }
    public bool Has_Red_Flags { get; set; }
    public string? Notes { get; set; }
    public string? Ownership_Notes { get; set; }
    public string? Vehicle_Status { get; set; }
<<<<<<< HEAD
    public long Row_Version { get; set; }
    public DateTime Created_At_Utc { get; set; }
    public DateTime Updated_At_Utc { get; set; }
}
=======
}
>>>>>>> upgrade-to-NET8-1
