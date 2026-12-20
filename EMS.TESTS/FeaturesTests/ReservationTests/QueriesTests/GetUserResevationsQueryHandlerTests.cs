using EMS.APPLICATION.Features.Reservation.Queries;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.ReservationTests.QueriesTests
{
    [TestClass]
    public class GetUserResevationsQueryHandlerTests
    {
        private Mock<IReservationRepository> _mockReservationRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private GetUserReservationsQueryHandler _handler;

        public GetUserResevationsQueryHandlerTests()
        {
            _mockReservationRepository = new Mock<IReservationRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new GetUserReservationsQueryHandler(_mockReservationRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_AllReservations()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var pageNumber = 1;
            var pageSize = 10;

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedReservations = new List<ReservationEntity>
            {
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 1", CheckInDate = new DateTime(2026, 1, 16, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 17, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 2", CheckInDate = new DateTime(2026, 1, 18, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 19, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 3", CheckInDate = new DateTime(2026, 1, 20, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 21, 10, 0, 0), AppUserId = appUserId }
            };

            var paginatedList = new PaginatedList<ReservationEntity>(expectedReservations, expectedReservations.Count(), pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockReservationRepository.Setup(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, null))
                .ReturnsAsync(paginatedList);

            var query = new GetUserReservationsQuery(userName, pageNumber, pageSize, null, null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedReservations.Count(), result.Value.Items.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockReservationRepository.Verify(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, null), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_BySearchTerm_Reservations()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var pageNumber = 1;
            var pageSize = 10;
            var searchTerm = "test";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedReservations = new List<ReservationEntity>
            {
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 1 Test", CheckInDate = new DateTime(2026, 1, 16, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 17, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 2 Test", CheckInDate = new DateTime(2026, 1, 18, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 19, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 3 Test", CheckInDate = new DateTime(2026, 1, 20, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 21, 10, 0, 0), AppUserId = appUserId }
            };

            var paginatedList = new PaginatedList<ReservationEntity>(expectedReservations, expectedReservations.Count(), pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockReservationRepository.Setup(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, searchTerm, null))
                .ReturnsAsync(paginatedList);

            var query = new GetUserReservationsQuery(userName, pageNumber, pageSize, searchTerm, null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedReservations.Count, result.Value.Items.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockReservationRepository.Verify(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, searchTerm, null), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_EmptyList_When_Resevations_NotFound()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var pageNumber = 1;
            var pageSize = 10;
            var searchTerm = "nonexistent";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var paginatedList = new PaginatedList<ReservationEntity>(new List<ReservationEntity>(), 0, pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockReservationRepository.Setup(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, searchTerm, null))
                .ReturnsAsync(paginatedList);

            var query = new GetUserReservationsQuery(userName, pageNumber, pageSize, searchTerm, null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(0, result.Value.Items.Count());
            _mockReservationRepository.Verify(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, searchTerm, null), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_SortedByCheckInDateAscending_Reservations()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var pageNumber = 1;
            var pageSize = 10;
            var sortOrder = "start_asc";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedReservations = new List<ReservationEntity>
            {
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 1", CheckInDate = new DateTime(2026, 1, 14, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 15, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 2", CheckInDate = new DateTime(2026, 1, 12, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 13, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 3", CheckInDate = new DateTime(2026, 1, 10, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 11, 10, 0, 0), AppUserId = appUserId }
            };

            var paginatedList = new PaginatedList<ReservationEntity>(expectedReservations, expectedReservations.Count(), pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockReservationRepository.Setup(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder))
                .ReturnsAsync(paginatedList);

            var query = new GetUserReservationsQuery(userName, pageNumber, pageSize, null, sortOrder);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedReservations.Count(), result.Value.Items.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockReservationRepository.Verify(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_SortedByCheckInDateDescending_Reservations()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var pageNumber = 1;
            var pageSize = 10;
            var sortOrder = "start_desc";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedReservations = new List<ReservationEntity>
            {
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 1", CheckInDate = new DateTime(2026, 1, 10, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 11, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 2", CheckInDate = new DateTime(2026, 1, 12, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 13, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 3", CheckInDate = new DateTime(2026, 1, 14, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 15, 10, 0, 0), AppUserId = appUserId }
            };

            var paginatedList = new PaginatedList<ReservationEntity>(expectedReservations, expectedReservations.Count(), pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockReservationRepository.Setup(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder))
                .ReturnsAsync(paginatedList);

            var query = new GetUserReservationsQuery(userName, pageNumber, pageSize, null, sortOrder);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedReservations.Count(), result.Value.Items.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockReservationRepository.Verify(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_SortedByCheckOutDateAscending_Reservations()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var pageNumber = 1;
            var pageSize = 10;
            var sortOrder = "end_asc";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedReservations = new List<ReservationEntity>
            {
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 1", CheckInDate = new DateTime(2026, 1, 14, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 15, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 2", CheckInDate = new DateTime(2026, 1, 12, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 13, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 3", CheckInDate = new DateTime(2026, 1, 10, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 11, 10, 0, 0), AppUserId = appUserId }
            };

            var paginatedList = new PaginatedList<ReservationEntity>(expectedReservations, expectedReservations.Count(), pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockReservationRepository.Setup(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder))
                .ReturnsAsync(paginatedList);

            var query = new GetUserReservationsQuery(userName, pageNumber, pageSize, null, sortOrder);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedReservations.Count(), result.Value.Items.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockReservationRepository.Verify(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_SortedByCheckOutDateDescending_Reservations()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var pageNumber = 1;
            var pageSize = 10;
            var sortOrder = "end_desc";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedReservations = new List<ReservationEntity>
            {
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 1", CheckInDate = new DateTime(2026, 1, 10, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 11, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 2", CheckInDate = new DateTime(2026, 1, 12, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 13, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 3", CheckInDate = new DateTime(2026, 1, 14, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 15, 10, 0, 0), AppUserId = appUserId }
            };

            var paginatedList = new PaginatedList<ReservationEntity>(expectedReservations, expectedReservations.Count(), pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockReservationRepository.Setup(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder))
                .ReturnsAsync(paginatedList);

            var query = new GetUserReservationsQuery(userName, pageNumber, pageSize, null, sortOrder);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedReservations.Count(), result.Value.Items.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockReservationRepository.Verify(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_Reservations_When_SortOrderDoesNotExist()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var pageNumber = 1;
            var pageSize = 10;
            var sortOrder = "nonexistent";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedReservations = new List<ReservationEntity>
            {
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 1", CheckInDate = new DateTime(2026, 1, 10, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 11, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 2", CheckInDate = new DateTime(2026, 1, 12, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 13, 10, 0, 0), AppUserId = appUserId },
                new ReservationEntity { Id = Guid.NewGuid(), Description = "Reservation 3", CheckInDate = new DateTime(2026, 1, 14, 10, 0, 0), CheckOutDate = new DateTime(2026, 1, 15, 10, 0, 0), AppUserId = appUserId }
            };

            var paginatedList = new PaginatedList<ReservationEntity>(expectedReservations, expectedReservations.Count(), pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockReservationRepository.Setup(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder))
                .ReturnsAsync(paginatedList);

            var query = new GetUserReservationsQuery(userName, pageNumber, pageSize, null, sortOrder);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedReservations.Count(), result.Value.Items.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockReservationRepository.Verify(x => x.GetUserReservationsAsync(appUserId, pageNumber, pageSize, null, sortOrder), Times.Once);
        }
    }
}
