using EMS.APPLICATION.Features.Employee.Queries;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.EmployeeTests.QueriesTests
{
    [TestClass]
    public class GetUserEmployeeByIdQueryHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private GetUserEmployeeByIdQueryHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new GetUserEmployeeByIdQueryHandler(_mockEmployeeRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_Employee_When_Found()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedEmployee = new EmployeeEntity
            {
                Id = employeeId,
                Name = "Employee",
                Email = "employee@example.com",
                Phone = "123-456-789",
                Salary = 5000,
                DateOfBirth = new DateTime(1990, 1, 1),
                EmploymentDate = new DateTime(2022, 1, 1),
                MedicalCheckValidUntil = new DateTime(2025, 1, 1)
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(appUser.UserName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeeByIdAsync(employeeId, appUser.Id))
                .ReturnsAsync(expectedEmployee);

            var query = new GetUserEmployeeByIdQuery(employeeId, userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedEmployee.Id, result.Value.Id);
            Assert.AreEqual(expectedEmployee.Name, result.Value.Name);
            Assert.AreEqual(expectedEmployee.Email, result.Value.Email);
            Assert.AreEqual(expectedEmployee.Phone, result.Value.Phone);
            Assert.AreEqual(expectedEmployee.Salary, result.Value.Salary);
            Assert.AreEqual(expectedEmployee.DateOfBirth, result.Value.DateOfBirth);
            Assert.AreEqual(expectedEmployee.EmploymentDate, result.Value.EmploymentDate);
            Assert.AreEqual(expectedEmployee.MedicalCheckValidUntil, result.Value.MedicalCheckValidUntil);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeByIdAsync(employeeId, appUserId), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_Failure_When_UserDoesNotExist()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var userName = "missing-user";

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync((AppUserEntity)null);

            var query = new GetUserEmployeeByIdQuery(employeeId, userName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("User not found.", result.Error);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeByIdAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public async Task Handle_Returns_Failure_When_EmployeeDoesNotExist()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(appUser.UserName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeeByIdAsync(employeeId, appUser.Id))
                 .ReturnsAsync((EmployeeEntity)null);

            var query = new GetUserEmployeeByIdQuery(employeeId, appUser.UserName);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("Employee not found.", result.Error);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeeByIdAsync(employeeId, appUserId), Times.Once);
        }
    }
}