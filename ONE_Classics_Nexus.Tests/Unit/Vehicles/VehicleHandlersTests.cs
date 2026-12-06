using FluentAssertions;
using ONE_Classics_Nexus.Application.Abstractions.Repositories;
using ONE_Classics_Nexus.Application.DTOs;
using ONE_Classics_Nexus.Application.Exceptions;
using ONE_Classics_Nexus.Application.Requests;
using ONE_Classics_Nexus.Application.UseCases.Vehicles;
using ONE_Classics_Nexus.Domain.Entities;

namespace ONE_Classics_Nexus.Tests.Unit.Vehicles;

public sealed class VehicleHandlersTests
{
    [Fact]
    public void VehicleDto_ConstructorPreservesVehicleDetails()
    {
        var dto = new VehicleDto(
            Guid.NewGuid(), "VIN", 1967, "Ford", "Mustang", null, "GT",
            "Coupe", null, null, null, 1234, "miles", "Red", "Black",
            null, DateTime.UtcNow);

        dto.SeriesName.Should().Be("GT");
        dto.Mileage.Should().Be(1234);
        dto.OdometerUnit.Should().Be("miles");
        dto.ExteriorColor.Should().Be("Red");
        dto.InteriorColor.Should().Be("Black");
    }

    [Fact]
    public async Task CreateVehicleHandler_ValidRequest_ReturnsVehicle()
    {
        var vehicleTypeId = Guid.NewGuid();
        var repository = new InMemoryVehicleRepository();
        var vehicleTypeRepository = new StubVehicleTypeRepository(vehicleTypeId, exists: true);
        var handler = new CreateVehicleHandler(repository, vehicleTypeRepository);

        var request = new CreateVehicleRequest
        {
            VehicleTypeId = vehicleTypeId,
            Vin = "1FAFP45X1WF123456",
            Year = 1967,
            Make = "Ford",
            Model = "Mustang",
            Mileage = 1000,
            OdometerUnit = "miles"
        };

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.VehicleId.Should().NotBeEmpty();
        result.Make.Should().Be("Ford");
        result.Model.Should().Be("Mustang");
    }

    [Fact]
    public async Task GetVehicleHandler_MissingVehicle_ReturnsNotFound()
    {
        var repository = new InMemoryVehicleRepository();
        var handler = new GetVehicleHandler(repository);

        Func<Task> act = async () => await handler.HandleAsync(Guid.NewGuid(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task ListVehiclesHandler_FilterByMake_ReturnsMatches()
    {
        var repository = new InMemoryVehicleRepository();
        repository.Seed(new[]
        {
            BuildVehicle("Ford", "Mustang", 1967),
            BuildVehicle("Chevrolet", "Camaro", 1969)
        });

        var handler = new ListVehiclesHandler(repository);
        var request = new ListVehiclesRequest { Make = "Ford", Page = 1, PageSize = 20 };

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.Items[0].Make.Should().Be("Ford");
    }

    [Fact]
    public async Task ListVehiclesHandler_PaginatesCorrectly()
    {
        var repository = new InMemoryVehicleRepository();
        repository.Seed(new[]
        {
            BuildVehicle("Ford", "Mustang", 1967),
            BuildVehicle("Ford", "Bronco", 1970),
            BuildVehicle("Ford", "Galaxie", 1965)
        });

        var handler = new ListVehiclesHandler(repository);
        var request = new ListVehiclesRequest { Page = 2, PageSize = 2 };

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.TotalCount.Should().Be(3);
    }

    [Fact]
    public async Task ListVehiclesHandler_ForwardsListingFilters()
    {
        var repository = new InMemoryVehicleRepository();
        var handler = new ListVehiclesHandler(repository);
        var request = new ListVehiclesRequest
        {
            Page = 2,
            PageSize = 10,
            Search = "classic",
            Vin = "VIN",
            YearFrom = 1960,
            YearTo = 1980,
            Make = "Ford",
            Model = "Mustang",
            Series = "GT",
            VehicleTypeId = Guid.NewGuid(),
            BodyStyle = "Coupe",
            Year = 1967,
            TitleStatus = "Clean",
            HasRedFlags = true,
            SortBy = "year",
            SortDirection = "asc"
        };

        await handler.HandleAsync(request, CancellationToken.None);

        repository.LastListRequest.Should().BeEquivalentTo(request);
    }

    [Fact]
    public async Task ListVehiclesHandler_ForwardsCancellationToken()
    {
        var repository = new InMemoryVehicleRepository();
        var handler = new ListVehiclesHandler(repository);
        using var cancellation = new CancellationTokenSource();

        await handler.HandleAsync(new ListVehiclesRequest(), cancellation.Token);

        repository.LastListCancellationToken.Should().Be(cancellation.Token);
    }

    private static Vehicle BuildVehicle(string make, string model, int year)
    {
        return Vehicle.Create(
            vehicleTypeId: Guid.NewGuid(),
            vin: Guid.NewGuid().ToString("N")[..17],
            year: year,
            make: make,
            marque: null,
            model: model,
            trim: null,
            seriesName: null,
            bodyStyle: null,
            chassisNumber: null,
            bodyNumber: null,
            engineNumber: null,
            engine: null,
            transmission: null,
            drivetrain: null,
            mileage: null,
            odometerUnit: "miles",
            odometerStatus: null,
            exteriorColor: null,
            interiorColor: null,
            titleStatus: null,
            authenticityProfile: null,
            originalityProfile: null,
            restorationLevel: null,
            documentationLevel: null,
            overallConditionScore: null,
            hasRedFlags: false,
            notes: null,
            ownershipNotes: null);
    }

    private sealed class StubVehicleTypeRepository : IVehicleTypeRepository
    {
        private readonly Guid _vehicleTypeId;
        private readonly bool _exists;

        public StubVehicleTypeRepository(Guid vehicleTypeId, bool exists)
        {
            _vehicleTypeId = vehicleTypeId;
            _exists = exists;
        }

        public Task<bool> ExistsByIdAsync(Guid vehicleTypeId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_exists && vehicleTypeId == _vehicleTypeId);
        }

        public Task<VehicleTypeRecord?> GetByIdAsync(Guid vehicleTypeId, CancellationToken cancellationToken = default)
        {
            var result = _exists && vehicleTypeId == _vehicleTypeId
                ? new VehicleTypeRecord(vehicleTypeId, "STD", "Standard", null, true, DateTime.UtcNow, DateTime.UtcNow)
                : null;

            return Task.FromResult(result);
        }

        public Task<IReadOnlyList<VehicleTypeRecord>> ListActiveAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<VehicleTypeRecord> result = _exists
                ? new[] { new VehicleTypeRecord(_vehicleTypeId, "STD", "Standard", null, true, DateTime.UtcNow, DateTime.UtcNow) }
                : Array.Empty<VehicleTypeRecord>();

            return Task.FromResult(result);
        }
    }

    private sealed class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly List<Vehicle> _vehicles = new();

        public ListVehiclesRequest? LastListRequest { get; private set; }
        public CancellationToken LastListCancellationToken { get; private set; }

        public void Seed(IEnumerable<Vehicle> vehicles)
        {
            _vehicles.Clear();
            _vehicles.AddRange(vehicles);
        }

        public Task<Vehicle> CreateAsync(Vehicle vehicle, CancellationToken ct)
        {
            _vehicles.Add(vehicle);
            return Task.FromResult(vehicle);
        }

        public Task<Vehicle?> GetByIdAsync(Guid vehicleId, CancellationToken ct)
        {
            return Task.FromResult(_vehicles.FirstOrDefault(v => v.VehicleId == vehicleId));
        }

        public Task<Vehicle?> UpdateAsync(Vehicle vehicle, CancellationToken ct)
        {
            var index = _vehicles.FindIndex(v => v.VehicleId == vehicle.VehicleId);
            if (index < 0)
            {
                return Task.FromResult<Vehicle?>(null);
            }

            _vehicles[index] = vehicle;
            return Task.FromResult<Vehicle?>(vehicle);
        }

        public Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> ListAsync(
            int page,
            int pageSize,
            string? search = null,
            string? vin = null,
            int? yearFrom = null,
            int? yearTo = null,
            string? make = null,
            string? model = null,
            string? series = null,
            Guid? vehicleTypeId = null,
            string? bodyStyle = null,
            int? year = null,
            int? mileage = null,
            string? exteriorColor = null,
            bool? hasRedFlags = null,
            string? titleStatus = null,
            string? sortBy = null,
            string? sortDirection = null,
            CancellationToken cancellationToken = default)
        {
            LastListRequest = new ListVehiclesRequest
            {
                Page = page,
                PageSize = pageSize,
                Search = search,
                Vin = vin,
                YearFrom = yearFrom,
                YearTo = yearTo,
                Make = make,
                Model = model,
                Series = series,
                VehicleTypeId = vehicleTypeId,
                BodyStyle = bodyStyle,
                Year = year,
                HasRedFlags = hasRedFlags,
                TitleStatus = titleStatus,
                SortBy = sortBy,
                SortDirection = sortDirection
            };
            LastListCancellationToken = cancellationToken;

            IEnumerable<Vehicle> query = _vehicles;

            if (!string.IsNullOrWhiteSpace(make))
            {
                query = query.Where(v => string.Equals(v.Make, make, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(model))
            {
                query = query.Where(v => string.Equals(v.Model, model, StringComparison.OrdinalIgnoreCase));
            }

            if (year.HasValue)
            {
                query = query.Where(v => v.Year == year.Value);
            }

            var filtered = query.ToList();
            var totalCount = filtered.Count;
            var pageItems = filtered
                .Skip((Math.Max(page, 1) - 1) * Math.Max(pageSize, 1))
                .Take(Math.Max(pageSize, 1))
                .ToList();

            return Task.FromResult(((IReadOnlyList<Vehicle>)pageItems, totalCount));
        }

        public Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> SearchAsync(SearchVehiclesRequest request, CancellationToken cancellationToken = default)
        {
            IEnumerable<Vehicle> query = _vehicles;
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(vehicle =>
                    vehicle.Make.Contains(request.Search, StringComparison.OrdinalIgnoreCase)
                    || vehicle.Model.Contains(request.Search, StringComparison.OrdinalIgnoreCase)
                    || vehicle.Vin?.Contains(request.Search, StringComparison.OrdinalIgnoreCase) == true);
            }

            if (!string.IsNullOrWhiteSpace(request.Make))
            {
                query = query.Where(vehicle => vehicle.Make.Contains(request.Make, StringComparison.OrdinalIgnoreCase));
            }

            if (request.YearFrom.HasValue)
            {
                query = query.Where(vehicle => vehicle.Year >= request.YearFrom.Value);
            }

            if (request.YearTo.HasValue)
            {
                query = query.Where(vehicle => vehicle.Year <= request.YearTo.Value);
            }

            var filtered = query.ToList();
            var items = filtered
                .Skip((Math.Max(request.Page, 1) - 1) * Math.Max(request.PageSize, 1))
                .Take(Math.Max(request.PageSize, 1))
                .ToList();

            return Task.FromResult(((IReadOnlyList<Vehicle>)items, filtered.Count));
        }

        public Task<bool> ArchiveAsync(Guid vehicleId, long expectedRowVersion, CancellationToken cancellationToken = default)
        {
            var vehicle = _vehicles.FirstOrDefault(v => v.VehicleId == vehicleId);
            if (vehicle is null || vehicle.RowVersion != expectedRowVersion)
            {
                return Task.FromResult(false);
            }

            vehicle.ChangeStatus("Archived");
            return Task.FromResult(true);
        }

        public Task<bool> MergeAsync(Guid sourceVehicleId, Guid targetVehicleId, CancellationToken cancellationToken = default)
        {
            var source = _vehicles.FirstOrDefault(v => v.VehicleId == sourceVehicleId);
            var targetExists = _vehicles.Any(v => v.VehicleId == targetVehicleId);
            if (source is null || !targetExists)
            {
                return Task.FromResult(false);
            }

            source.ChangeStatus("Merged");
            return Task.FromResult(true);
        }

        public Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> ListAsync(int page, int pageSize, string make, string model, int? year, string titleStatus, CancellationToken cancellationToken)
        {
            LastListRequest = new ListVehiclesRequest
            {
                Page = page,
                PageSize = pageSize,
                Make = make,
                Model = model,
                Year = year,
                TitleStatus = titleStatus
            };
            LastListCancellationToken = cancellationToken;

            var filtered = _vehicles
                .Where(v =>
                    (string.IsNullOrEmpty(make) || v.Make == make) &&
                    (string.IsNullOrEmpty(model) || v.Model == model) &&
                    (!year.HasValue || v.Year == year.Value) &&
                    (string.IsNullOrEmpty(titleStatus) || v.TitleStatus == titleStatus))
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult(((IReadOnlyList<Vehicle>)filtered, filtered.Count));
        }
    }
}
