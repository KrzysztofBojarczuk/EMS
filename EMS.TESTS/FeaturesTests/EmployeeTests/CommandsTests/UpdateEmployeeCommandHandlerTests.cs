using EMS.APPLICATION.Dtos;
using EMS.APPLICATION.Features.Employee.Commands;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.EmployeeTests.CommandsTests
{
    [TestClass]
    public class UpdateEmployeeCommandHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private UpdateEmployeeCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new UpdateEmployeeCommandHandler(_mockEmployeeRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_UpdateEmployee_Returns_UpdatedEmployee()
        {
            // Arrange
            var employeeId = Guid.NewGuid();

            var user = new AppUserEntity
            {
                Id = "user-id-123",
                UserName = "test-user"
            };

            var employeeDto = new EmployeeCreateDto
            {
                Name = "Employee",
                Email = "employee@example.com",
                Phone = "123-456-789",
                Salary = 60000m,
                DateOfBirth = new DateTime(1990, 1, 1),
                EmploymentDate = new DateTime(2022, 1, 1),
                MedicalCheckValidUntil = new DateTime(2025, 1, 1)
            };

            var updatedEmployee = new EmployeeEntity
            {
                Id = employeeId,
                Name = employeeDto.Name,
                Email = employeeDto.Email,
                Phone = employeeDto.Phone,
                Salary = employeeDto.Salary,
                DateOfBirth = employeeDto.DateOfBirth,
                EmploymentDate = employeeDto.EmploymentDate,
                MedicalCheckValidUntil = employeeDto.MedicalCheckValidUntil,
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(user.UserName)).ReturnsAsync(user);

            _mockEmployeeRepository.Setup(x => x.UpdateEmployeeAsync(employeeId, user.Id, It.IsAny<EmployeeEntity>()))
                .ReturnsAsync(updatedEmployee);

            var command = new UpdateEmployeeCommand(employeeId, user.UserName, employeeDto);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(updatedEmployee.Id, result.Value.Id);
            Assert.AreEqual(updatedEmployee.Name, result.Value.Name);
            Assert.AreEqual(updatedEmployee.Email, result.Value.Email);
            Assert.AreEqual(updatedEmployee.Phone, result.Value.Phone);
            Assert.AreEqual(updatedEmployee.Salary, result.Value.Salary);
            Assert.AreEqual(updatedEmployee.DateOfBirth, result.Value.DateOfBirth);
            Assert.AreEqual(updatedEmployee.EmploymentDate, result.Value.EmploymentDate);
            Assert.AreEqual(updatedEmployee.MedicalCheckValidUntil, result.Value.MedicalCheckValidUntil);
            _mockUserManager.Verify(x => x.FindByNameAsync(user.UserName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.UpdateEmployeeAsync(employeeId, user.Id, It.IsAny<EmployeeEntity>()), Times.Once);
        }
    }
}
