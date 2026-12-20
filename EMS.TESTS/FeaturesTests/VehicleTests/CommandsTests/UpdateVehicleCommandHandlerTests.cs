using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Vehicle.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Enums;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.VehicleTests.CommandsTests
{
    [TestClass]
    public class UpdateVehicleCommandHandlerTests
    {
        private Mock<IVehicleRepository> _mockVehicleRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private UpdateVehicleCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockVehicleRepository = new Mock<IVehicleRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new UpdateVehicleCommandHandler(_mockVehicleRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_UpdateVehicle_Returns_UpdatedVehicle()
        {
            // Arrange
            var vehicleId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var vehicleDto = new VehicleCreateDto
            {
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
                IsAvailable = true
            };

            var updatedVehicle = new VehicleEntity
            {
                Id = vehicleId,
                Brand = vehicleDto.Brand,
                Model = vehicleDto.Model,
                Name = vehicleDto.Name,
                RegistrationNumber = vehicleDto.RegistrationNumber,
                Mileage = vehicleDto.Mileage,
                VehicleType = vehicleDto.VehicleType,
                DateOfProduction = vehicleDto.DateOfProduction,
                InsuranceOcValidUntil = vehicleDto.InsuranceOcValidUntil,
                InsuranceOcCost = vehicleDto.InsuranceOcCost,
                TechnicalInspectionValidUntil = vehicleDto.TechnicalInspectionValidUntil,
                IsAvailable = vehicleDto.IsAvailable,
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockVehicleRepository.Setup(x => x.UpdateVehicleAsync(vehicleId, appUser.Id, It.IsAny<VehicleEntity>()))
                .ReturnsAsync(updatedVehicle);

            var command = new UpdateVehicleCommand(vehicleId, userName, vehicleDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(updatedVehicle.Id, result.Value.Id);
            Assert.AreEqual(updatedVehicle.Brand, result.Value.Brand);
            Assert.AreEqual(updatedVehicle.Model, result.Value.Model);
            Assert.AreEqual(updatedVehicle.Name, result.Value.Name);
            Assert.AreEqual(updatedVehicle.RegistrationNumber, result.Value.RegistrationNumber);
            Assert.AreEqual(updatedVehicle.Mileage, result.Value.Mileage);
            Assert.AreEqual(updatedVehicle.VehicleType, result.Value.VehicleType);
            Assert.AreEqual(updatedVehicle.InsuranceOcCost, result.Value.InsuranceOcCost);
            Assert.AreEqual(updatedVehicle.IsAvailable, result.Value.IsAvailable);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockVehicleRepository.Verify(x => x.UpdateVehicleAsync(vehicleId, appUserId, It.IsAny<VehicleEntity>()), Times.Once);
        }
    }
}