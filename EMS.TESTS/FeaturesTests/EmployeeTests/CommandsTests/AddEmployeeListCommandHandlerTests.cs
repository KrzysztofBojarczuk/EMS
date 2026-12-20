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
    public class AddEmployeeListCommandHandlerTests
    {
        private Mock<IEmployeeRepository> _mockEmployeeRepository;
        private Mock<UserManager<AppUserEntity>> _mockUserManager;
        private Mock<ILogsRepository> _mockLogsRepository;
        private AddEmployeeListCommandHandler _handler;

        [TestInitialize]
        public void Setup()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockLogsRepository = new Mock<ILogsRepository>();
            var store = new Mock<IUserStore<AppUserEntity>>();
            _mockUserManager = new Mock<UserManager<AppUserEntity>>(store.Object, null, null, null, null, null, null, null, null);
            _handler = new AddEmployeeListCommandHandler(_mockEmployeeRepository.Object, _mockUserManager.Object, _mockLogsRepository.Object);
        }

        [TestMethod]
        public async Task Handle_AddEmployeeList_When_ListAlreadyExists_Returns_Failure()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var employeeListDto = new EmployeeListsCreateDto
            {
                Name = "EmployeeList",
                EmployeeIds = new List<Guid>
                {
                    Guid.NewGuid()
                }
            };

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.EmployeeListExistsForAddAsync(employeeListDto.Name, appUserId)).ReturnsAsync(true);

            var command = new AddEmployeeListCommand(employeeListDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("A list with that name already exists.", result.Error);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.EmployeeListExistsForAddAsync(employeeListDto.Name, appUserId), Times.Once);
            _mockEmployeeRepository.Verify(x => x.AddEmployeeListsAsync(It.IsAny<EmployeeListsEntity>(), It.IsAny<List<Guid>>()), Times.Never);
        }

        [TestMethod]
        public async Task Handle_AddEmployeeList_And_Returns_EmployeeList_Successful_Result()
        {
            // Arrange
            var userName = "test-user";
            var appUserId = "user-id-123";

            var appUser = new AppUserEntity
            {
                Id = appUserId,
                UserName = userName
            };

            var employeeListDto = new EmployeeListsCreateDto
            {
                Name = "EmployeeList",
                EmployeeIds = new List<Guid>
                {
                    Guid.NewGuid(),
                    Guid.NewGuid()
                }
            };

            var employeeListId = Guid.NewGuid();

            _mockUserManager.Setup(x => x.FindByNameAsync(userName)).ReturnsAsync(appUser);

            _mockEmployeeRepository.Setup(x => x.EmployeeListExistsForAddAsync(employeeListDto.Name, appUserId)).ReturnsAsync(false);

            _mockEmployeeRepository.Setup(x => x.AddEmployeeListsAsync(It.IsAny<EmployeeListsEntity>(), employeeListDto.EmployeeIds))
                .ReturnsAsync((EmployeeListsEntity list, List<Guid> _) =>
                {
                    employeeListId = list.Id;
                    return list;
                });

            var command = new AddEmployeeListCommand(employeeListDto, userName);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(employeeListId, result.Value.Id);
            Assert.AreEqual(employeeListDto.Name, result.Value.Name);
            _mockUserManager.Verify(x => x.FindByNameAsync(userName), Times.Once);
            _mockEmployeeRepository.Verify(x => x.EmployeeListExistsForAddAsync(employeeListDto.Name, appUserId), Times.Once);
            _mockEmployeeRepository.Verify(x => x.AddEmployeeListsAsync(It.IsAny<EmployeeListsEntity>(), employeeListDto.EmployeeIds), Times.Once);
        }
    }
}
