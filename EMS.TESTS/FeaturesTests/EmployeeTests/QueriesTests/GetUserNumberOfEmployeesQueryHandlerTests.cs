using EMS.APPLICATION.Features.Employee.Queries;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.EmployeeTests.QueriesTests
{
    [TestClass]
    public class GetUserNumberOfEmployeesQueryHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private GetUserNumberOfEmployeesQueryHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(Mock.Of<IUserStore<AppUserEntity>>(), null, null, null, null, null, null, null, null);
            _handler = new GetUserNumberOfEmployeesQueryHandler(_mockEmployeeRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_NumberOfUserEmployees()
        {
            // Arrange
            var expectedCount = 3;
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserNumberOfEmployeesAsync(appUserId))
                .ReturnsAsync(expectedCount);

            var query = new GetUserNumberOfEmployeesQuery(userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedCount, result.Value);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserNumberOfEmployeesAsync(appUserId), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_Zero_When_UserHasNoEmployees()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserNumberOfEmployeesAsync(appUserId))
                .ReturnsAsync(0);

            var query = new GetUserNumberOfEmployeesQuery(userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(0, result.Value);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserNumberOfEmployeesAsync(appUserId), Times.Once);
        }
    }
}