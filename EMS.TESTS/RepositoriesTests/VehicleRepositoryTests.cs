using EMS.CORE.Entities;
using EMS.CORE.Enums;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Data;
using EMS.INFRASTRUCTURE.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace EMS.TESTS.RepositoriesTests
{
    [TestClass]
    public class VehicleRepositoryTests
    {
        private AppDbContext _context;
        private IVehicleRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _repository = new VehicleRepository(_context);
        }

        [TestMethod]
        public async Task AddVehicleAsync_Returns_Vehicle()
        {
            // Arrange
            var vehicle = new VehicleEntity
            {
                Brand = "Vehicle",
                Model = "Vehicle",
                Name = "Vehicle",
                RegistrationNumber = "ABC1111",
                Mileage = 1000,
                VehicleType = VehicleType.Car,
                DateOfProduction = new DateTime(2020, 1, 1),
                InsuranceOcValidUntil = new DateTime(2020, 1, 1),
                InsuranceOcCost = 1000,
                TechnicalInspectionValidUntil = new DateTime(2020, 1, 1),
                IsAvailable = true,
                AppUserId = "user-id-123",
            };

            // Act
            var result = await _repository.AddVehicleAsync(vehicle);

            var vehicleCount = await _context.Vehicles.CountAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(vehicle.Brand, result.Brand);
            Assert.AreEqual(vehicle.Model, result.Model);
            Assert.AreEqual(vehicle.Name, result.Name);
            Assert.AreEqual(vehicle.RegistrationNumber, result.RegistrationNumber);
            Assert.AreEqual(vehicle.Mileage, result.Mileage);
            Assert.AreEqual(vehicle.VehicleType, result.VehicleType);
            Assert.AreEqual(vehicle.DateOfProduction, result.DateOfProduction);
            Assert.AreEqual(vehicle.InsuranceOcValidUntil, result.InsuranceOcValidUntil);
            Assert.AreEqual(vehicle.InsuranceOcCost, result.InsuranceOcCost);
            Assert.AreEqual(vehicle.TechnicalInspectionValidUntil, result.TechnicalInspectionValidUntil);
            Assert.AreEqual(vehicle.IsAvailable, result.IsAvailable);
            Assert.AreEqual(vehicle.AppUserId, result.AppUserId);
            Assert.AreNotEqual(Guid.Empty, result.Id);
            Assert.AreEqual(1, vehicleCount);
        }

        [TestMethod]
        public async Task GetUserVehicleByIdAsync_When_VehicleExists_Returns_Vehicle()
        {
            // Arrange
            var vehicleId = Guid.NewGuid();
            var userId = "user-id-123";

            var vehicle = new VehicleEntity
            {
                Id = vehicleId,
                Brand = "Vehicle",
                Model = "Vehicle",
                Name = "Vehicle",
                RegistrationNumber = "ABC1111",
                Mileage = 1000,
                VehicleType = VehicleType.Car,
                DateOfProduction = new DateTime(2020, 1, 1),
                InsuranceOcValidUntil = new DateTime(2020, 1, 1),
                InsuranceOcCost = 1000,
                TechnicalInspectionValidUntil = new DateTime(2020, 1, 1),
                IsAvailable = true,
                AppUserId = userId,
            };

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehicleByIdAsync(vehicleId, userId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(vehicle.Brand, result.Brand);
            Assert.AreEqual(vehicle.Model, result.Model);
            Assert.AreEqual(vehicle.Name, result.Name);
            Assert.AreEqual(vehicle.RegistrationNumber, result.RegistrationNumber);
            Assert.AreEqual(vehicle.Mileage, result.Mileage);
            Assert.AreEqual(vehicle.VehicleType, result.VehicleType);
            Assert.AreEqual(vehicle.DateOfProduction, result.DateOfProduction);
            Assert.AreEqual(vehicle.InsuranceOcValidUntil, result.InsuranceOcValidUntil);
            Assert.AreEqual(vehicle.InsuranceOcCost, result.InsuranceOcCost);
            Assert.AreEqual(vehicle.TechnicalInspectionValidUntil, result.TechnicalInspectionValidUntil);
            Assert.AreEqual(vehicle.IsAvailable, result.IsAvailable);
            Assert.AreEqual(userId, result.AppUserId);
        }

        [TestMethod]
        public async Task GetVehicleByIdAsync_When_VehicleDoesNotExist_Returns_Null()
        {
            // Arrange
            var vehicleId = Guid.NewGuid();
            var userId = "user-id-123";

            // Act
            var result = await _repository.GetUserVehicleByIdAsync(vehicleId, userId);

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_Returns_AllUserVehicles()
        {
            // Arrange
            var appUserId1 = "user-id-123";
            var appUserId2 = "user-id-1234";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId2 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 5", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId2 }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId1, 1, 10, null, null, null, null, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_BySearchTerm_Returns_Vehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var searchTerm = "test";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, searchTerm, null, null, null, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Items.Count());
            Assert.AreEqual(vehicles[0].Brand, result.Items.First().Brand);
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_When_VehiclesDoesNotExist_Returns_EmptyList()
        {
            // Arrange
            var appUserId = "user-id-123";
            var searchTerm = "nonexistent";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, searchTerm, null, null, null, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Items.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_When_UserHasNoVehicles_Returns_EmptyList()
        {
            // Arrange
            var appUserId = "user-id-123";

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Items.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_ByVehicleType_Returns_Vehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var vehicleType = new List<VehicleType> { VehicleType.Truck };

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Truck, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, vehicleType, null, null, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Items.Count());
            Assert.AreEqual(vehicles[2].Brand, result.Items.First().Brand);
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_ByDateRange_Returns_Vehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var dateFrom = new DateTime(2010, 1, 1);
            var dateTo = new DateTime(2015, 1, 1);

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2011, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2014, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, dateFrom, dateTo, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Items.Count());
            Assert.IsTrue(result.Items.All(x => x.DateOfProduction >= dateFrom && x.DateOfProduction <= dateTo));
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByMileageAscending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "mileage_asc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2011, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderBy(x => x.Mileage).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByMileageDescending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "mileage_desc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2011, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderByDescending(x => x.Mileage).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByDateOfProductionAscending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "date_asc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderBy(x => x.DateOfProduction).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByDateOfProductionDescending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "date_desc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderByDescending(x => x.DateOfProduction).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByInsuranceOcValidUntilAscending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "insurance_oc_asc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2022, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2021, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderBy(x => x.InsuranceOcValidUntil).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByInsuranceOcValidUntilDescending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "insurance_oc_desc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2022, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2021, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderByDescending(x => x.InsuranceOcValidUntil).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByInsuranceOcCostAscending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "insurance_cost_asc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2022, 1, 1), InsuranceOcCost = 3000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2021, 1, 1), InsuranceOcCost = 2000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderBy(x => x.InsuranceOcCost).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByInsuranceOcCostDescending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "insurance_cost_desc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2022, 1, 1), InsuranceOcCost = 3000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2021, 1, 1), InsuranceOcCost = 2000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderByDescending(x => x.InsuranceOcCost).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByTechnicalInspectionValidUntilAscending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "inspection_asc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2022, 1, 1), InsuranceOcCost = 3000, TechnicalInspectionValidUntil = new DateTime(2022, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2021, 1, 1), InsuranceOcCost = 2000, TechnicalInspectionValidUntil = new DateTime(2021, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderBy(x => x.TechnicalInspectionValidUntil).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_SortedByTechnicalInspectionValidUntilDescending_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "inspection_desc";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2022, 1, 1), InsuranceOcCost = 3000, TechnicalInspectionValidUntil = new DateTime(2022, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2021, 1, 1), InsuranceOcCost = 2000, TechnicalInspectionValidUntil = new DateTime(2021, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderByDescending(x => x.TechnicalInspectionValidUntil).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesAsync_When_SortedDoesNotExist_Returns_SortedVehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var sortOrder = "nonexistent";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 3000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2022, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 2000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2021, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesAsync(appUserId, 1, 10, null, null, null, null, sortOrder);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Items.Count());
            CollectionAssert.AreEqual(vehicles.OrderByDescending(x => x.DateOfProduction).ToList(), result.Items.ToList());
        }

        [TestMethod]
        public async Task GetUserVehiclesForTaskAddAsync_Returns_AllVehicles()
        {
            // Arrange
            var appUserId1 = "user-id-123";
            var appUserId2 = "user-id-1234";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = false, AppUserId = appUserId1, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 5", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId2, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 6", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId2, TaskId = null }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesForTaskAddAsync(appUserId1, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesForTaskAddAsync_BySearchTerm_Returns_Vehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var searchTerm = "test";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = false, AppUserId = appUserId, TaskId = null }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesForTaskAddAsync(appUserId, searchTerm);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
            Assert.AreEqual(vehicles[0].Name, result.First().Name);
        }

        [TestMethod]
        public async Task GetUserVehiclesForTaskAddAsync_When_VehiclesDoesNotExist_Returns_EmptyList()
        {
            // Arrange
            var appUserId = "user-id-123";
            var searchTerm = "nonexistent";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = false, AppUserId = appUserId, TaskId = null }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesForTaskAddAsync(appUserId, searchTerm);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesForTaskAddAsync_When_UserHasNoVehicles_Returns_EmptyList()
        {
            // Arrange
            var appUserId = "user-id-123";

            // Act
            var result = await _repository.GetUserVehiclesForTaskAddAsync(appUserId, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesForTasUpdateAsync_Returns_OnlyVehicleWithTaskOrNull()
        {
            // Arrange
            var appUserId1 = "user-id-123";
            var appUserId2 = "user-id-1234";
            var taskId1 = Guid.NewGuid();
            var taskId2 = Guid.NewGuid();

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = false, AppUserId = appUserId1, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1, TaskId = taskId2 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 5", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1, TaskId = taskId2 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 6", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 7", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId2, TaskId = null },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 8", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId2, TaskId = null }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesForTaskUpdateAsync(appUserId1, taskId1, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesForTasUpdateAsync_BySearchTerm_Returns_Vehicles()
        {
            // Arrange
            var appUserId = "user-id-123";
            var taskId1 = Guid.NewGuid();
            var taskId2 = Guid.NewGuid();
            var searchTerm = "test";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId2 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 5", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId2 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 6", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = null }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesForTaskUpdateAsync(appUserId, taskId1, searchTerm);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
            Assert.AreEqual(vehicles[0].Name, result.First().Name);
        }

        [TestMethod]
        public async Task GetUserVehiclesForTasUpdateAsync_When_VehiclesDoesNotExist_Returns_EmptyList()
        {
            // Arrange
            var appUserId = "user-id-123";
            var taskId1 = Guid.NewGuid();
            var taskId2 = Guid.NewGuid();
            var searchTerm = "nonexistent";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3 Test", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId2 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 5", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = taskId2 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 6", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = new DateTime(2020, 1, 1), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId, TaskId = null }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesForTaskUpdateAsync(appUserId, taskId1, searchTerm);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesForTasUpdateAsync_When_UserHasNoVehicles_Returns_EmptyList()
        {
            // Arrange
            var appUserId = "user-id-123";
            var taskId = Guid.NewGuid();

            // Act
            var result = await _repository.GetUserVehiclesForTaskUpdateAsync(appUserId, taskId, null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [TestMethod]
        public async Task GetUserVehiclesStatsAsync_Returns_CorrectStats()
        {
            // Arrange
            var appUserId1 = "user-id-123";
            var appUserId2 = "user-id-1234";

            var vehicles = new List<VehicleEntity>
            {
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 1", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = DateTime.UtcNow.AddYears(-2), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 2", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = DateTime.UtcNow.AddYears(-2), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 3", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = DateTime.UtcNow.AddYears(-2), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = true, AppUserId = appUserId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 4", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = DateTime.UtcNow.AddYears(-2), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = false, AppUserId = appUserId1 },
                new VehicleEntity { Id = Guid.NewGuid(), Brand = "Vehicle 5", Model = "Vehicle", Name = "Vehicle", RegistrationNumber = "ABC1111", Mileage = 1000, VehicleType = VehicleType.Car, DateOfProduction = DateTime.UtcNow.AddYears(-2), InsuranceOcValidUntil = new DateTime(2020, 1, 1), InsuranceOcCost = 1000, TechnicalInspectionValidUntil = new DateTime(2020, 1, 1), IsAvailable = false, AppUserId = appUserId2 }
            };

            _context.Vehicles.AddRange(vehicles);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetUserVehiclesStatsAsync(appUserId1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(3, result.ActiveVehicles);
            Assert.AreEqual(1, result.InactiveVehicles);
            Assert.AreEqual(4000, result.TotalInsuranceCost);
            Assert.AreEqual(1000, result.AverageInsuranceCost);
        }

        [TestMethod]
        public async Task GetUserVehiclesStatsAsync_When_UserHasNoVehicles_Returns_CorrectStats()
        {
            // Arrange
            var appUserId = "user-id-123";

            // Act
            var result = await _repository.GetUserVehiclesStatsAsync(appUserId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.ActiveVehicles);
            Assert.AreEqual(0, result.InactiveVehicles);
            Assert.AreEqual(0, result.TotalInsuranceCost);
            Assert.AreEqual(0, result.AverageInsuranceCost);
        }

        [TestMethod]
        public async Task UpdateVehicleAsync_When_VehicleExists_Returns_Vehicle()
        {
            // Arrange
            var appUserId = "user-id-123";

            var vehicle = new VehicleEntity
            {
                Id = Guid.NewGuid(),
                Brand = "Vehicle",
                Model = "Vehicle",
                Name = "Vehicle",
                RegistrationNumber = "ABC1111",
                Mileage = 1000,
                VehicleType = VehicleType.Car,
                DateOfProduction = new DateTime(2020, 1, 1),
                InsuranceOcValidUntil = new DateTime(2020, 1, 1),
                InsuranceOcCost = 1000,
                TechnicalInspectionValidUntil = new DateTime(2020, 1, 1),
                IsAvailable = true,
                AppUserId = appUserId
            };

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            var updatedVehicle = new VehicleEntity
            {
                Brand = "Vehicle Test",
                Model = "Vehicle",
                Name = "Vehicle",
                RegistrationNumber = "ABC1111",
                Mileage = 2000,
                VehicleType = VehicleType.Car,
                DateOfProduction = new DateTime(2020, 1, 1),
                InsuranceOcValidUntil = new DateTime(2020, 1, 1),
                InsuranceOcCost = 2000,
                TechnicalInspectionValidUntil = new DateTime(2020, 1, 1),
                IsAvailable = true,
                AppUserId = appUserId
            };

            // Act
            var result = await _repository.UpdateVehicleAsync(vehicle.Id, appUserId, updatedVehicle);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(updatedVehicle.Brand, result.Brand);
            Assert.AreEqual(updatedVehicle.Model, result.Model);
            Assert.AreEqual(updatedVehicle.Name, result.Name);
            Assert.AreEqual(updatedVehicle.RegistrationNumber, result.RegistrationNumber);
            Assert.AreEqual(updatedVehicle.Mileage, result.Mileage);
            Assert.AreEqual(updatedVehicle.VehicleType, result.VehicleType);
            Assert.AreEqual(updatedVehicle.DateOfProduction.Date, result.DateOfProduction.Date);
            Assert.AreEqual(updatedVehicle.InsuranceOcValidUntil.Date, result.InsuranceOcValidUntil.Date);
            Assert.AreEqual(updatedVehicle.InsuranceOcCost, result.InsuranceOcCost);
            Assert.AreEqual(updatedVehicle.TechnicalInspectionValidUntil.Date, result.TechnicalInspectionValidUntil.Date);
            Assert.AreEqual(updatedVehicle.IsAvailable, result.IsAvailable);
        }

        [TestMethod]
        public async Task UpdateVehicleAsync_When_VehicleDoesNotExist_Returns_Entity()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();
            var appUserId = "user-id-123";

            var updatedVehicle = new VehicleEntity
            {
                Id = Guid.NewGuid(),
                Brand = "Vehicle",
                Model = "Vehicle",
                Name = "Vehicle",
                RegistrationNumber = "ABC1111",
                Mileage = 2000,
                VehicleType = VehicleType.Car,
                DateOfProduction = new DateTime(2020, 1, 1),
                InsuranceOcValidUntil = new DateTime(2020, 1, 1),
                InsuranceOcCost = 2000,
                TechnicalInspectionValidUntil = new DateTime(2020, 1, 1),
                IsAvailable = true,
                AppUserId = appUserId
            };

            // Act
            var result = await _repository.UpdateVehicleAsync(nonExistentId, appUserId, updatedVehicle);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(updatedVehicle.Brand, result.Brand);
            Assert.AreEqual(updatedVehicle.Model, result.Model);
            Assert.AreEqual(updatedVehicle.Name, result.Name);
            Assert.AreEqual(updatedVehicle.RegistrationNumber, result.RegistrationNumber);
            Assert.AreEqual(updatedVehicle.Mileage, result.Mileage);
            Assert.AreEqual(updatedVehicle.VehicleType, result.VehicleType);
            Assert.AreEqual(updatedVehicle.DateOfProduction.Date, result.DateOfProduction.Date);
            Assert.AreEqual(updatedVehicle.InsuranceOcValidUntil.Date, result.InsuranceOcValidUntil.Date);
            Assert.AreEqual(updatedVehicle.InsuranceOcCost, result.InsuranceOcCost);
            Assert.AreEqual(updatedVehicle.TechnicalInspectionValidUntil.Date, result.TechnicalInspectionValidUntil.Date);
            Assert.AreEqual(updatedVehicle.IsAvailable, result.IsAvailable);
        }

        [TestMethod]
        public async Task DeleteVehicleAsync_When_VehicleExists_Returns_True()
        {
            // Arrange
            var appUserId = "user-id-123";

            var vehicle = new VehicleEntity
            {
                Id = Guid.NewGuid(),
                Brand = "Vehicle",
                Model = "Vehicle",
                Name = "Vehicle",
                RegistrationNumber = "ABC1111",
                Mileage = 2000,
                VehicleType = VehicleType.Car,
                DateOfProduction = new DateTime(2020, 1, 1),
                InsuranceOcValidUntil = new DateTime(2020, 1, 1),
                InsuranceOcCost = 2000,
                TechnicalInspectionValidUntil = new DateTime(2020, 1, 1),
                IsAvailable = true,
                AppUserId = appUserId
            };

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            var vehicleCountBefore = await _context.Vehicles.CountAsync();

            // Act
            var result = await _repository.DeleteVehicleAsync(vehicle.Id, appUserId);

            var deletedVehicle = await _context.Vehicles.FirstOrDefaultAsync(x => x.Id == vehicle.Id && x.AppUserId == appUserId);

            var vehicleCountAfter = await _context.Vehicles.CountAsync();

            // Assert
            Assert.IsTrue(result);
            Assert.IsNull(deletedVehicle);
            Assert.AreEqual(vehicleCountBefore - 1, vehicleCountAfter);
        }

        [TestMethod]
        public async Task DeleteVehicleAsync_When_VehicleDoesNotExist_Returns_False()
        {
            // Arrange
            var appUserId = "user-id-123";

            // Act
            var result = await _repository.DeleteVehicleAsync(Guid.NewGuid(), appUserId);

            // Assert
            Assert.IsFalse(result);
        }
    }
}