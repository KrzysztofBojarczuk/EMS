using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Employee.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.Features.EmployeeTests.CommandsTests
{
    [TestClass]
    public class AddEmployeeCommandHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private AddEmployeeCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new AddEmployeeCommandHandler(_mockEmployeeRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_AddEmployee_And_Returns_Employee()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var employeeDto = new EmployeeCreateDto
            {
                Name = "Employee",
                Email = "employee@example.com",
                Phone = "123-456-789",
                Salary = 50000m,
                DateOfBirth = new DateTime(1990, 1, 1),
                EmploymentDate = new DateTime(2022, 1, 1),
                MedicalCheckValidUntil = new DateTime(2025, 1, 1),
                EmployeeListId = Guid.NewGuid()
            };

            var employeeId = Guid.NewGuid();

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.AddEmployeeAsync(It.IsAny<EmployeeEntity>()))
                .ReturnsAsync((EmployeeEntity employee) =>
                {
                    employee.Id = employeeId;
                    return employee;
                });

            var command = new AddEmployeeCommand(employeeDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(employeeId, result.Value.Id);
            Assert.AreEqual(employeeDto.Name, result.Value.Name);
            Assert.AreEqual(employeeDto.Email, result.Value.Email);
            Assert.AreEqual(employeeDto.Phone, result.Value.Phone);
            Assert.AreEqual(employeeDto.Salary, result.Value.Salary);
            Assert.AreEqual(employeeDto.DateOfBirth, result.Value.DateOfBirth);
            Assert.AreEqual(employeeDto.EmploymentDate, result.Value.EmploymentDate);
            Assert.AreEqual(employeeDto.MedicalCheckValidUntil, result.Value.MedicalCheckValidUntil);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.AddEmployeeAsync(It.IsAny<EmployeeEntity>()), Times.Once);
        }
    }
}
