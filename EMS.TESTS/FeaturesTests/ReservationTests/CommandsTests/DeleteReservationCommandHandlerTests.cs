using EMS.APPLICATION.Features.Reservation.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.ReservationTests.CommandsTests
{
    [TestClass]
    public class DeleteReservationCommandHandlerTests
    {
        private Mock<IReservationRepository> _mockReservationRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private DeleteReservationCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockReservationRepository = new Mock<IReservationRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new DeleteReservationCommandHandler(_mockReservationRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_ShouldReturnTrue_When_ReservationIsDeletedSuccessfully()
        {
            // Arrange
            var reservationId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";
            var expectedResult = true;

            var user = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };


            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(user);


            _mockReservationRepository.Setup(x => x.DeleteReservationAsync(reservationId, appUserId))
                .ReturnsAsync(expectedResult);

            var command = new DeleteReservationCommand(reservationId, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result);
            _mockReservationRepository.Verify(x => x.DeleteReservationAsync(reservationId, appUserId), Times.Once);
        }

        [TestMethod]
        public async Task Handle_ShouldReturnFalse_When_ReservationDeletionFails()
        {
            // Arrange
            var reservationId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";
            var expectedResult = false;

            var user = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(user);

            _mockReservationRepository.Setup(x => x.DeleteReservationAsync(reservationId, appUserId))
                .ReturnsAsync(expectedResult);

            var command = new DeleteReservationCommand(reservationId, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsFalse(result);
            _mockReservationRepository.Verify(x => x.DeleteReservationAsync(reservationId, appUserId), Times.Once);
        }
    }
}