using EMS.APPLICATION.Features.Employee.Queries;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.EmployeeTests.QueriesTests
{
    [TestClass]
    public class GetUserEmployeeListByIdQueryHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private GetUserEmployeeListByIdQueryHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new GetUserEmployeeListByIdQueryHandler(_mockEmployeeRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_EmployeeList_When_Found()
        {
            // Arrange
            var employeeListId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedEmployeeList = new EmployeeListsEntity
            {
                Id = employeeListId,
                Name = "EmployeeList",
                AppUserId = appUserId,
                EmployeesEntities = new List<EmployeeEntity> { new EmployeeEntity { Id = Guid.NewGuid(), Name = "Employee" } }
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeeListByIdAsync(employeeListId, appUser.Id)).ReturnsAsync(expectedEmployeeList);

            var query = new GetUserEmployeeListByIdQuery(employeeListId, userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(employeeListId, result.Value.Id);
            Assert.AreEqual(expectedEmployeeList.Name, result.Value.Name);
            Assert.AreEqual(1, result.Value.Employees.Count);
            Assert.AreEqual(expectedEmployeeList.EmployeesEntities.Single().Id, result.Value.Employees.Single().Id);
            _mockUserManager.Verify(x => x.FindByNameAsync(appUser.UserName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeListByIdAsync(employeeListId, appUser.Id), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_Failure_When_UserDoesNotExist()
        {
            // Arrange
            var employeeListId = Guid.NewGuid();

            var userName = "unknown-user";

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync((AppUserEntity)null);

            var query = new GetUserEmployeeListByIdQuery(employeeListId, userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("User not found.", result.Error);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeListByIdAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public async Task Handle_Returns_Failure_When_EmployeeListDoesNotExist()
        {
            // Arrange
            var employeeListId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeeListByIdAsync(employeeListId, appUser.Id)).ReturnsAsync((EmployeeListsEntity)null);

            var query = new GetUserEmployeeListByIdQuery(employeeListId, userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("Employee list not found.", result.Error);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeListByIdAsync(employeeListId, appUserId), Times.Once);
        }
    }
}
