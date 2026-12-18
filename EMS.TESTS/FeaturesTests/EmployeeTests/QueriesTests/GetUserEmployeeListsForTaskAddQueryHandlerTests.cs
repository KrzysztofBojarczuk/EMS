using EMS.APPLICATION.Features.Employee.Queries;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.EmployeeTests.QueriesTests
{
    [TestClass]
    public class GetUserEmployeeListsForTaskAddQueryHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private GetUserEmployeeListsForTaskAddQueryHandler _handler;

        public GetUserEmployeeListsForTaskAddQueryHandlerTests()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(Mock.Of<IUserStore<AppUserEntity>>(), null, null, null, null, null, null, null, null);
            _handler = new GetUserEmployeeListsForTaskAddQueryHandler(_mockEmployeeRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_AllEmployeeLists()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedEmployeeLists = new List<EmployeeListsEntity>
            {
                new EmployeeListsEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "EmployeeList 1",
                    AppUserId = appUserId,
                    EmployeesEntities = new List<EmployeeEntity>
                    {
                        new EmployeeEntity { Name = "Employee 1" },
                        new EmployeeEntity { Name = "Employee 2" }
                    }
                },
                new EmployeeListsEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "EmployeeList 2",
                    AppUserId = appUserId,
                    EmployeesEntities = new List<EmployeeEntity>
                    {
                        new EmployeeEntity { Name = "Employee 3" }
                    }
                },
                new EmployeeListsEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "EmployeeList 3",
                    AppUserId = appUserId,
                    EmployeesEntities = new List<EmployeeEntity>
                    {
                        new EmployeeEntity { Name = "Employee 4" }
                    }
                }
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeeListsForTaskAddAsync(appUserId, null))
                .ReturnsAsync(expectedEmployeeLists);

            var query = new GetUserEmployeeListsForTaskAddQuery(userName, null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedEmployeeLists.Count(), result.Value.Count());
            Assert.AreEqual(expectedEmployeeLists[0].Name, result.Value.First().Name);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeListsForTaskAddAsync(appUserId, null), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_BySearchTerm_EmployeeLists()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var searchTerm = "test";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            }
            ;

            var expectedEmployeeLists = new List<EmployeeListsEntity>
            {
                new EmployeeListsEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "EmployeeList 1 Test",
                    AppUserId = appUserId,
                    EmployeesEntities = new List<EmployeeEntity>
                    {
                        new EmployeeEntity { Name = "Employee 1" },
                        new EmployeeEntity { Name = "Employee 2" }
                    }
                },
                new EmployeeListsEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "EmployeeList 2 Test",
                    AppUserId = appUserId,
                    EmployeesEntities = new List<EmployeeEntity>
                    {
                        new EmployeeEntity { Name = "Employee 3" }
                    }
                }
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeeListsForTaskAddAsync(appUserId, searchTerm))
                .ReturnsAsync(expectedEmployeeLists);

            var query = new GetUserEmployeeListsForTaskAddQuery(userName, searchTerm);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedEmployeeLists.Count(), result.Value.Count());
            Assert.AreEqual(expectedEmployeeLists[0].Name, result.Value.First().Name);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeListsForTaskAddAsync(appUserId, searchTerm), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_EmptyList_When_EmployeeLists_NotFound()
        {
            // Arrange
            var appUserId = "user-id-123";
            var userName = "test-user";
            var searchTerm = "nonexistent";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeeListsForTaskAddAsync(appUserId, searchTerm))
                .ReturnsAsync(new List<EmployeeListsEntity>());

            var query = new GetUserEmployeeListsForTaskAddQuery(userName, searchTerm);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(0, result.Value.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeListsForTaskAddAsync(appUserId, searchTerm), Times.Once);
        }
    }
}