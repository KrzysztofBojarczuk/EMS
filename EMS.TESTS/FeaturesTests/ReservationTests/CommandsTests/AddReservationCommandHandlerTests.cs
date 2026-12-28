using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Reservation.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.ReservationTests.CommandsTests
{
    [TestClass]
    public class AddReservationCommandHandlerTests
    {
        private Mock<IReservationRepository> _mockReservationRepository;
        private Mock<ILocalRepository> _mockLocalRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private AddReservationCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockReservationRepository = new Mock<IReservationRepository>();
            _mockLocalRepository = new Mock<ILocalRepository>();
            var userStore = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(userStore.Object, null, null, null, null, null, null, null, null);
            _handler = new AddReservationCommandHandler(_mockReservationRepository.Object, _mockLocalRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_AddReservation_When_LocalNotFound_Returns_Failure()
        {
            // Arrange
            // Arrange
            var localId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var reservationDto = new ReservationCreateDto
            {
                Description = "Reservation",
                CheckInDate = new DateTime(2026, 1, 15, 10, 0, 0),
                CheckOutDate = new DateTime(2026, 1, 17, 10, 0, 0),
                LocalId = localId
            };

            var expectedFailureMessage = "Local not found.";

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockLocalRepository.Setup(x => x.GetUserLocalByIdAsync(localId, appUserId))
                .ReturnsAsync((LocalEntity)null);

            var command = new AddReservationCommand(reservationDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(expectedFailureMessage, result.Error);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockLocalRepository.Verify(x => x.GetUserLocalByIdAsync(localId, appUserId), Times.Once);
            _mockReservationRepository.Verify(x => x.IsLocalBusyAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
            _mockReservationRepository.Verify(x => x.AddReservationAsync(It.IsAny<ReservationEntity>()), Times.Never);
        }

        [TestMethod]
        public async Task Handle_AddReservation_When_LocalNeedsRepair_Returns_Failure()
        {
            // Arrange
            var localId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var reservationDto = new ReservationCreateDto
            {
                Description = "Reservation",
                CheckInDate = new DateTime(2026, 1, 15, 10, 0, 0),
                CheckOutDate = new DateTime(2026, 1, 17, 10, 0, 0),
                LocalId = localId
            };

            var local = new LocalEntity
            {
                Id = localId,
                NeedsRepair = true
            };

            var expectedFailureMessage = "Local is under repair.";

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockLocalRepository.Setup(x => x.GetUserLocalByIdAsync(localId, appUserId)).ReturnsAsync(local);

            var command = new AddReservationCommand(reservationDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(expectedFailureMessage, result.Error);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockLocalRepository.Verify(x => x.GetUserLocalByIdAsync(localId, appUserId), Times.Once);
            _mockReservationRepository.Verify(x => x.IsLocalBusyAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
            _mockReservationRepository.Verify(x => x.AddReservationAsync(It.IsAny<ReservationEntity>()), Times.Never);
        }

        [TestMethod]
        public async Task Handle_AddReservation_When_LocalIsBusy_Returns_Failure()
        {
            // Arrange
            var localId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var reservationDto = new ReservationCreateDto
            {
                Description = "Reservation",
                CheckInDate = new DateTime(2026, 1, 15, 10, 0, 0),
                CheckOutDate = new DateTime(2026, 1, 17, 10, 0, 0),
                LocalId = localId
            };

            var local = new LocalEntity
            {
                Id = localId,
                NeedsRepair = false
            };

            var expectedFailureMessage = "Local is already reserved in the given time period.";

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockLocalRepository.Setup(x => x.GetUserLocalByIdAsync(localId, appUserId)).ReturnsAsync(local);

            _mockReservationRepository.Setup(x => x.IsLocalBusyAsync(localId, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(true);

            var command = new AddReservationCommand(reservationDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(expectedFailureMessage, result.Error);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockLocalRepository.Verify(x => x.GetUserLocalByIdAsync(localId, appUserId), Times.Once);
            _mockReservationRepository.Verify(x => x.IsLocalBusyAsync(localId, It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Once);
            _mockReservationRepository.Verify(x => x.AddReservationAsync(It.IsAny<ReservationEntity>()), Times.Never);
        }

        [TestMethod]
        public async Task Handle_AddReservation_And_Returns_Reservation_Successful_Result()
        {
            // Arrange
            var localId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var reservationDto = new ReservationCreateDto
            {
                Description = "Reservation",
                CheckInDate = new DateTime(2026, 1, 15, 10, 0, 0),
                CheckOutDate = new DateTime(2026, 1, 17, 10, 0, 0),
                LocalId = localId
            };

            var local = new LocalEntity
            {
                Id = localId,
                NeedsRepair = false
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockLocalRepository.Setup(x => x.GetUserLocalByIdAsync(localId, appUserId)).ReturnsAsync(local);

            _mockReservationRepository.Setup(x => x.IsLocalBusyAsync(localId, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                    .ReturnsAsync(false);

            _mockReservationRepository.Setup(x => x.AddReservationAsync(It.IsAny<ReservationEntity>()))
                    .ReturnsAsync((ReservationEntity savedReservation) =>
                    {
                        savedReservation.Id = Guid.NewGuid();
                        return savedReservation;
                    });

            var command = new AddReservationCommand(reservationDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(reservationDto.Description, result.Value.Description);
            Assert.AreEqual(reservationDto.CheckInDate, result.Value.CheckInDate);
            Assert.AreEqual(reservationDto.CheckOutDate, result.Value.CheckOutDate);
            Assert.AreNotEqual(Guid.Empty, result.Value.Id);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockLocalRepository.Verify(x => x.GetUserLocalByIdAsync(localId, appUserId), Times.Once);
            _mockReservationRepository.Verify(x => x.IsLocalBusyAsync(localId, It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Once);
            _mockReservationRepository.Verify(x => x.AddReservationAsync(It.Is<ReservationEntity>(savedReservation => savedReservation.AppUserId == "user-id-123")), Times.Once);
        }
    }
}