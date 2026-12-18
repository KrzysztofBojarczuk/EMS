using EMS.APPLICATION.Features.Employee.Queries;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace EMS.TESTS.Features.EmployeeTests.QueriesTests
{
    [TestClass]
    public class GetUserEmployeesForListAddQueryHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private GetUserEmployeesForListAddQueryHandler _handler;

        public GetUserEmployeesForListAddQueryHandlerTests()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(Mock.Of<IUserStore<AppUserEntity>>(), null, null, null, null, null, null, null, null);
            _handler = new GetUserEmployeesForListAddQueryHandler(_mockEmployeeRepository.Object, _mockUserManager.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_AllEmployees()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedEmployees = new List<EmployeeEntity>
            {
                new EmployeeEntity { Id = Guid.NewGuid(), Name = "Employee 1", Email = "employee1@example.com", Phone = "123-456-789", Salary = 5000, DateOfBirth = new DateTime(1990, 1, 1), EmploymentDate = new DateTime(2022, 1, 1), MedicalCheckValidUntil = new DateTime(2025, 1, 1) },
                new EmployeeEntity { Id = Guid.NewGuid(), Name = "Employee 2", Email = "employee2@example.com", Phone = "123-456-789", Salary = 5000, DateOfBirth = new DateTime(1991, 1, 1), EmploymentDate = new DateTime(2022, 2, 2), MedicalCheckValidUntil = new DateTime(2025, 2, 2) },
                new EmployeeEntity { Id = Guid.NewGuid(), Name = "Employee 3", Email = "employee3@example.com", Phone = "123-456-789", Salary = 5000, DateOfBirth = new DateTime(1992, 1, 1), EmploymentDate = new DateTime(2022, 3, 3), MedicalCheckValidUntil = new DateTime(2025, 3, 3) }
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeesForListAddAsync(appUserId, null))
                .ReturnsAsync(expectedEmployees);

            var query = new GetUserEmployeesForListAddQuery(userName, null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedEmployees.Count(), result.Value.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeesForListAddAsync(appUserId, null), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_BySearchTerm_Employees()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var searchTerm = "test";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var expectedEmployees = new List<EmployeeEntity>
            {
                new EmployeeEntity { Id = Guid.NewGuid(), Name = "Employee 1 Test", Email = "employee1@example.com", Phone = "123-456-789", Salary = 5000, DateOfBirth = new DateTime(1990, 1, 1), EmploymentDate = new DateTime(2022, 1, 1), MedicalCheckValidUntil = new DateTime(2025, 1, 1) },
                new EmployeeEntity { Id = Guid.NewGuid(), Name = "Employee 2 Test", Email = "employee2@example.com", Phone = "123-456-789", Salary = 5000, DateOfBirth = new DateTime(1991, 1, 1), EmploymentDate = new DateTime(2022, 2, 2), MedicalCheckValidUntil = new DateTime(2025, 2, 2) }
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeesForListAddAsync(appUserId, searchTerm))
                .ReturnsAsync(expectedEmployees);

            var query = new GetUserEmployeesForListAddQuery(userName, searchTerm);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedEmployees.Count(), result.Value.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeesForListAddAsync(appUserId, searchTerm), Times.Once);
        }

        [TestMethod]
        public async Task Handle_Returns_EmptyList_When_Employees_NotFound()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";
            var searchTerm = "nonexistent";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName))
                .ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.GetUserEmployeesForListAddAsync(appUserId, searchTerm))
                .ReturnsAsync(new List<EmployeeEntity>());

            var query = new GetUserEmployeesForListAddQuery(userName, searchTerm);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(0, result.Value.Count());
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.GetUserEmployeesForListAddAsync(appUserId, searchTerm), Times.Once);
        }
    }
}