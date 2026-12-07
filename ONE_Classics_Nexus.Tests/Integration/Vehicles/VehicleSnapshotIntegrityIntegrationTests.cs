using FluentAssertions;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using ONE_Classics_Nexus.API.Contracts.Appraisals;
using ONE_Classics_Nexus.API.Contracts.Vehicles;
using ONE_Classics_Nexus.Domain.Entities;
using ONE_Classics_Nexus.Infrastructure.Database;
using ONE_Classics_Nexus.Infrastructure.Repositories.Appraisal;
using ONE_Classics_Nexus.Infrastructure.Repositories.Vehicle;
using ONE_Classics_Nexus.Tests.Integration.Infrastructure;
using System.Net;
using System.Net.Http.Json;

namespace ONE_Classics_Nexus.Tests.Integration.Vehicles;

public sealed class VehicleSnapshotIntegrityIntegrationTests : IClassFixture<NexusApiFactory>
{
    private readonly HttpClient _client;
    private readonly TestDatabaseHelper _db;
    private readonly MySqlConnectionFactory _connectionFactory;

    public VehicleSnapshotIntegrityIntegrationTests(NexusApiFactory factory)
    {
        _client = factory.CreateClient();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Test.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Missing ConnectionStrings:DefaultConnection for integration tests.");

        _db = new TestDatabaseHelper(connectionString);
        _connectionFactory = new MySqlConnectionFactory(configuration);
    }

    [Fact(DisplayName = "VSI-001 Create appraisal from vehicle creates subject snapshot")]
    public async Task CreateAppraisal_FromVehicle_CreatesSubjectSnapshot()
    {
        var vehicleTypeId = await _db.GetAnyVehicleTypeIdAsync(TestContext.Current.CancellationToken)
            ?? throw new InvalidOperationException("The test database must contain at least one vehicle type.");
        var vehicleRequest = VehicleTestData.CreateValidRequest(vehicleTypeId);
        var vin = VehicleTestData.GetRequiredVin(vehicleRequest);

        Guid vehicleId = Guid.Empty;
        Guid appraisalId = Guid.Empty;

        try
        {
            var vehicle = await CreateVehicleAsync(vehicleRequest);
            vehicleId = vehicle.VehicleId;

            var appraisal = await CreateAppraisalAsync(vehicleId);
            appraisalId = appraisal.AppraisalId;

            var snapshot = await _db.GetSnapshotByAppraisalIdAsync(appraisalId, TestContext.Current.CancellationToken);

            snapshot.Should().NotBeNull();
            snapshot!.Vehicle_Id.Should().Be(vehicleId.ToString());
            snapshot.Appraisal_Id.Should().Be(appraisalId.ToString());
            snapshot.Vin.Should().Be(vin);
            snapshot.Snapshot_Status.Should().Be("Draft");

            var repository = new AppraisalSubjectSnapshotRepository(_connectionFactory);
            var persistedSnapshot = await repository.GetByAppraisalIdAsync(appraisalId, TestContext.Current.CancellationToken);
            persistedSnapshot.Should().NotBeNull();
            persistedSnapshot!.AppraisalId.Should().Be(appraisalId);
            persistedSnapshot.VehicleId.Should().Be(vehicleId);
            persistedSnapshot.Vin.Should().Be(vin);
            persistedSnapshot.SnapshotStatus.Should().Be("Draft");
        }
        finally
        {
            if (appraisalId != Guid.Empty)
            {
                await _db.DeleteInspectionsByAppraisalAsync(appraisalId, TestContext.Current.CancellationToken);
                await _db.DeleteAppraisalAsync(appraisalId, TestContext.Current.CancellationToken);
            }

            await CleanupVehicleAsync(vehicleId, vin);
        }
    }

    [Fact(DisplayName = "Appraisal creation rolls back when snapshot insertion fails")]
    public async Task CreateAppraisal_WhenSnapshotInsertFails_RollsBackAppraisal()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var vehicleTypeId = await _db.GetAnyVehicleTypeIdAsync(cancellationToken)
            ?? throw new InvalidOperationException("The test database must contain at least one vehicle type.");
        var request = VehicleTestData.CreateValidRequest(vehicleTypeId);
        var vin = VehicleTestData.GetRequiredVin(request);
        var vehicleId = Guid.Empty;
        var appraisalId = Guid.Empty;

        try
        {
            var createdVehicle = await CreateVehicleAsync(request);
            vehicleId = createdVehicle.VehicleId;
            var vehicleRepository = new VehicleRepository(_connectionFactory);
            var vehicle = await vehicleRepository.GetByIdAsync(vehicleId, cancellationToken);
            vehicle.Should().NotBeNull();

            var appraisal = Appraisal.Create(vehicleId);
            appraisalId = appraisal.AppraisalId;
            var snapshot = AppraisalSubjectSnapshot.CreateDraft(appraisalId, vehicle!);
            snapshot.Approve(Guid.NewGuid());

            var appraisalRepository = new AppraisalRepository(_connectionFactory);
            Func<Task> create = async () => await appraisalRepository.CreateWithSnapshotAsync(appraisal, snapshot, cancellationToken);
            var error = await create.Should().ThrowAsync<MySqlException>();
            error.Which.Number.Should().Be(1452);
            (await appraisalRepository.GetByIdAsync(appraisalId, cancellationToken)).Should().BeNull();
            (await _db.GetSnapshotByAppraisalIdAsync(appraisalId, cancellationToken)).Should().BeNull();
        }
        finally
        {
            if (appraisalId != Guid.Empty)
            {
                await _db.DeleteAppraisalAsync(appraisalId, TestContext.Current.CancellationToken);
            }

            await CleanupVehicleAsync(vehicleId, vin);
        }
    }

    [Fact(DisplayName = "VSI-002 Vehicle update after snapshot approval does not change snapshot")]
    public async Task VehicleUpdate_AfterSnapshotApproval_DoesNotChangeSnapshot()
    {
        var vehicleTypeId = await _db.GetAnyVehicleTypeIdAsync(TestContext.Current.CancellationToken)
            ?? throw new InvalidOperationException("The test database must contain at least one vehicle type.");
        var vehicleRequest = VehicleTestData.CreateValidRequest(vehicleTypeId);
        var vin = VehicleTestData.GetRequiredVin(vehicleRequest);

        Guid vehicleId = Guid.Empty;
        Guid appraisalId = Guid.Empty;

        try
        {
            var vehicle = await CreateVehicleAsync(vehicleRequest);
            vehicleId = vehicle.VehicleId;

            var appraisal = await CreateAppraisalAsync(vehicleId);
            appraisalId = appraisal.AppraisalId;

            var originalSnapshot = await _db.GetSnapshotByAppraisalIdAsync(appraisalId, TestContext.Current.CancellationToken);
            originalSnapshot.Should().NotBeNull();

            await _db.SetSnapshotStatusAsync(appraisalId, "Approved", TestContext.Current.CancellationToken);

            var current = await GetVehicleAsync(vehicleId);
            var updateRequest = BuildUpdateRequest(current, make: "UpdatedMasterMake");

            var updateResponse = await _client.PutAsJsonAsync($"/api/vehicles/{vehicleId}", updateRequest, cancellationToken: TestContext.Current.CancellationToken);
            updateResponse.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NoContent);

            var snapshotAfterVehicleUpdate = await _db.GetSnapshotByAppraisalIdAsync(appraisalId, TestContext.Current.CancellationToken);
            snapshotAfterVehicleUpdate.Should().NotBeNull();
            snapshotAfterVehicleUpdate!.Make.Should().Be(originalSnapshot!.Make);
            snapshotAfterVehicleUpdate.Vin.Should().Be(originalSnapshot.Vin);
            snapshotAfterVehicleUpdate.Snapshot_Status.Should().Be("Approved");
        }
        finally
        {
            if (appraisalId != Guid.Empty)
            {
                await _db.DeleteInspectionsByAppraisalAsync(appraisalId, TestContext.Current.CancellationToken);
                await _db.DeleteAppraisalAsync(appraisalId, TestContext.Current.CancellationToken);
            }

            await CleanupVehicleAsync(vehicleId, vin);
        }
    }

    [Fact(DisplayName = "VSI-003 Snapshot refresh for draft appraisal requires explicit action")]
    public async Task SnapshotRefresh_DraftAppraisal_RequiresExplicitAction()
    {
        var vehicleTypeId = await _db.GetAnyVehicleTypeIdAsync(TestContext.Current.CancellationToken)
            ?? throw new InvalidOperationException("The test database must contain at least one vehicle type.");
        var vehicleRequest = VehicleTestData.CreateValidRequest(vehicleTypeId);
        var vin = VehicleTestData.GetRequiredVin(vehicleRequest);

        Guid vehicleId = Guid.Empty;
        Guid appraisalId = Guid.Empty;

        try
        {
            var vehicle = await CreateVehicleAsync(vehicleRequest);
            vehicleId = vehicle.VehicleId;

            var appraisal = await CreateAppraisalAsync(vehicleId);
            appraisalId = appraisal.AppraisalId;

            var snapshotBeforeUpdate = await _db.GetSnapshotByAppraisalIdAsync(
                appraisalId, 
                TestContext.Current.CancellationToken);
            snapshotBeforeUpdate.Should().NotBeNull();

            var current = await GetVehicleAsync(vehicleId);
            var updateRequest = BuildUpdateRequest(current, make: "DraftMasterUpdate");

            var updateResponse = await _client.PutAsJsonAsync($"/api/vehicles/{vehicleId}", updateRequest, cancellationToken: TestContext.Current.CancellationToken);
            updateResponse.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NoContent);

            var snapshotAfterUpdate = await _db.GetSnapshotByAppraisalIdAsync(appraisalId, TestContext.Current.CancellationToken);
            snapshotAfterUpdate.Should().NotBeNull();
            snapshotAfterUpdate!.Make.Should().Be(snapshotBeforeUpdate!.Make);
            snapshotAfterUpdate.Snapshot_Status.Should().Be("Draft");
        }
        finally
        {
            if (appraisalId != Guid.Empty)
            {
                await _db.DeleteInspectionsByAppraisalAsync(appraisalId, TestContext.Current.CancellationToken);
                await _db.DeleteAppraisalAsync(appraisalId, TestContext.Current.CancellationToken);
            }

            await CleanupVehicleAsync(vehicleId, vin);
        }
    }

    private static UpdateVehicleRequest BuildUpdateRequest(VehicleResponse vehicle, string make)
    {
        return new UpdateVehicleRequest
        {
            RowVersion = vehicle.RowVersion,
            VehicleTypeId = vehicle.VehicleTypeId,
            Vin = vehicle.Vin,
            Year = vehicle.Year,
            Make = make,
            Model = vehicle.Model,
            Trim = vehicle.Trim,
            SeriesName = vehicle.SeriesName,
            BodyStyle = vehicle.BodyStyle,
            Drivetrain = vehicle.Drivetrain,
            Engine = vehicle.Engine,
            Transmission = vehicle.Transmission,
            Mileage = vehicle.Mileage,
            OdometerUnit = vehicle.OdometerUnit,
            ExteriorColor = vehicle.ExteriorColor,
            InteriorColor = vehicle.InteriorColor,
            TitleStatus = vehicle.TitleStatus,
            AuthenticityProfile = vehicle.AuthenticityProfile,
            RestorationLevel = vehicle.RestorationLevel,
            DocumentationLevel = vehicle.DocumentationLevel,
            OverallConditionScore = vehicle.OverallConditionScore,
            HasRedFlags = vehicle.HasRedFlags,
            Notes = vehicle.Notes,
            OwnershipNotes = vehicle.OwnershipNotes
        };
    }

    private async Task<VehicleResponse> CreateVehicleAsync(CreateVehicleRequest request)
    {
        var response = await _client.PostAsJsonAsync("/api/vehicles", request);
        var body = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Match(
            status => status == HttpStatusCode.Created || status == HttpStatusCode.OK,
            $"POST /api/vehicles should succeed, but returned {(int)response.StatusCode}: {body}");

        var created = await response.Content.ReadAsAsync<VehicleResponse>();
        created.Should().NotBeNull();

        return created!;
    }

    private async Task<VehicleResponse> GetVehicleAsync(Guid vehicleId)
    {
        var response = await _client.GetAsync($"/api/vehicles/{vehicleId}");
        var body = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.OK,
            $"GET /api/vehicles/{vehicleId} should succeed, but returned {(int)response.StatusCode}: {body}");

        var vehicle = await response.Content.ReadAsAsync<VehicleResponse>();
        vehicle.Should().NotBeNull();

        return vehicle!;
    }

    private async Task<AppraisalResponse> CreateAppraisalAsync(Guid vehicleId)
    {
        var request = new CreateAppraisalRequest(
            vehicleId,
            $"APR-{Guid.NewGuid():N}"[..12],
            null,
            null,
            null,
            null,
            "Standard",
            "Draft",
            null,
            null,
            null,
            null,
            null);

        var response = await _client.PostAsJsonAsync("/api/appraisals", request);
        var body = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(
            HttpStatusCode.Created,
            $"POST /api/appraisals should succeed, but returned {(int)response.StatusCode}: {body}");

        var appraisal = await response.Content.ReadAsAsync<AppraisalResponse>();
        appraisal.Should().NotBeNull();

        return appraisal!;
    }

    private async Task CleanupVehicleAsync(Guid vehicleId, string vin)
    {
        if (vehicleId != Guid.Empty)
        {
            await _db.DeleteInspectionsByVehicleAsync(vehicleId);
            await _db.DeleteAppraisalsByVehicleAsync(vehicleId);
            await _db.DeleteVehicleAsync(vehicleId);
            return;
        }

        await _db.DeleteVehicleByVinAsync(vin);
    }
}
