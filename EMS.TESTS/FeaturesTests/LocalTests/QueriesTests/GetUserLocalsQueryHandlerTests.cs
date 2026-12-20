using EMS.APPLICATION.Features.Local.Queries;
using EMS.CORE.Entities;
using EMS.INFRASTRUCTURE.Extensions;
using EMS.INFRASTRUCTURE.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.LocalTests.QueriesTests
{
    [TestClass]
    public class GetUserLocalsQueryHandlerTests
    {
        private Mock<ILocalRepository> _mockLocalRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private GetUserLocalsQueryHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockLocalRepository = new Mock<ILocalRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new GetUserLocalsQueryHandler(_mockLocalRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_AllLocals()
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

            var expectedLocals = new List<LocalEntity>
            {
                new LocalEntity
                {
                    Id = Guid.NewGuid(),
                    Description = "Local 1",
                    LocalNumber = 1,
                    Surface = 100.0,
                    NeedsRepair = false,
                    AppUserId = appUserId,
                    ReservationsEntities = new List<ReservationEntity>
                    {
                        new ReservationEntity
                        {
                            Id = Guid.NewGuid(),
                            Description = "Reservation 1",
                            CheckInDate = new DateTime(2026, 1, 10),
                            CheckOutDate = new DateTime(2026, 1, 12)
                        }
                    }
                },
                new LocalEntity { Id = Guid.NewGuid(), Description = "Local 2", LocalNumber = 2, Surface = 150.0, NeedsRepair = false, AppUserId = appUserId },
                new LocalEntity { Id = Guid.NewGuid(), Description = "Local 3", LocalNumber = 3, Surface = 200.0, NeedsRepair = false, AppUserId = appUserId }
            };

            var paginatedList = new PaginatedList<LocalEntity>(expectedLocals, expectedLocals.Count, pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockLocalRepository.Setup(x => x.GetUserLocalsAsync(appUserId, pageNumber, pageSize, null)).ReturnsAsync(paginatedList);

            // Act
            var result = await _handler.Handle(new GetUserLocalsQuery(userName, pageNumber, pageSize, null), CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedLocals.Count, result.Value.Items.Count());
            Assert.AreEqual(expectedLocals[0].Description, result.Value.Items[0].Description);
            Assert.AreEqual(expectedLocals[0].ReservationsEntities.Count, result.Value.Items[0].Reservations.Count);
            Assert.AreEqual(expectedLocals[0].ReservationsEntities.First().Description, result.Value.Items[0].Reservations.First().Description);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockLocalRepository.Verify(x => x.GetUserLocalsAsync(appUserId, pageNumber, pageSize, null), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_Locals_BySearchTerm()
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

            var expectedLocals = new List<LocalEntity>
            {
                new LocalEntity { Id = Guid.NewGuid(), Description = "Local 1 Test", LocalNumber = 1, Surface = 100.0, NeedsRepair = false, AppUserId = appUserId },
                new LocalEntity { Id = Guid.NewGuid(), Description = "Local 2 Test", LocalNumber = 2, Surface = 150.0, NeedsRepair = false, AppUserId = appUserId },
                new LocalEntity { Id = Guid.NewGuid(), Description = "Local 3 Test", LocalNumber = 3, Surface = 200.0, NeedsRepair = false, AppUserId = appUserId }
            };


            var paginatedList = new PaginatedList<LocalEntity>(expectedLocals, expectedLocals.Count(), pageNumber, pageSize);

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockLocalRepository.Setup(x => x.GetUserLocalsAsync(appUserId, pageNumber, pageSize, searchTerm)).ReturnsAsync(paginatedList);

            // Act
            var result = await _handler.Handle(new GetUserLocalsQuery(userName, pageNumber, pageSize, searchTerm), CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedLocals.Count(), result.Value.Items.Count());
            Assert.AreEqual(expectedLocals[0].Description, result.Value.Items[0].Description);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockLocalRepository.Verify(x => x.GetUserLocalsAsync(appUserId, pageNumber, pageSize, searchTerm), Times.Once);
        }
    }
}