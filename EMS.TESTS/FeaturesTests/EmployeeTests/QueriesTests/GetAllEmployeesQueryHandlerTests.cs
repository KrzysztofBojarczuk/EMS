using EMS.APPLICATION.Features.Employee.Queries;
using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using EMS.INFRASTRUCTURE.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EMS.TESTS.FeaturesTests.EmployeeTests.QueriesTests
{
    [TestClass]
    public class GetAllEmployeesQueryHandlerTests
    {
        private readonly Mock<IEmployeeRepository> _mockEmployeeRepository;
        private readonly GetAllEmployeesQueryHandler _handler;

        public GetAllEmployeesQueryHandlerTests()
        {
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _handler = new GetAllEmployeesQueryHandler(_mockEmployeeRepository.Object);
        }

        [TestMethod]
        public async Task Handle_Returns_AllEmployeesAsDtos()
        {
            // Arrange
            const int pageNumber = 1;
            const int pageSize = 10;
            var expectedEmployees = new List<EmployeeEntity>
            {
                new EmployeeEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "Employee 1",
                    Email = "employee1@example.com",
                    Phone = "123-456-789",
                    Salary = 1000,
                    DateOfBirth = new DateTime(1990, 1, 1),
                    EmploymentDate = new DateTime(2021, 1, 1),
                    MedicalCheckValidUntil = new DateTime(2022, 1, 1)
                },
                new EmployeeEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "Employee 2",
                    Email = "employee2@example.com",
                    Phone = "987-654-321",
                    Salary = 2000,
                    DateOfBirth = new DateTime(1991, 2, 2),
                    EmploymentDate = new DateTime(2022, 2, 2),
                    MedicalCheckValidUntil = new DateTime(2023, 2, 2)
                }
            };
            var paginatedList = new PaginatedList<EmployeeEntity>(expectedEmployees, expectedEmployees.Count, pageNumber, pageSize);

            _mockEmployeeRepository.Setup(repository => repository.GetAllEmployeesAsync(pageNumber, pageSize, null, null))
                .ReturnsAsync(paginatedList);

            var query = new GetAllEmployeesQuery(pageNumber, pageSize, null, null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(result.IsFailure);
            Assert.IsNull(result.Error);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(expectedEmployees.Count(), result.Value.Items.Count());
            _mockEmployeeRepository.Verify(repository => repository.GetAllEmployeesAsync(pageNumber, pageSize, null, null), Times.Once);
        }

        [TestMethod]
        public async Task Handle_ForwardsSearchTermAndSortOrder()
        {
            // Arrange
            const int pageNumber = 2;
            const int pageSize = 5;
            const string searchTerm = "test";
            const string sortOrder = "salary_desc";
            var expectedEmployees = new List<EmployeeEntity>
            {
                new EmployeeEntity
                {
                    Id = Guid.NewGuid(),
                    Name = "Test Employee",
                    Email = "test@example.com",
                    Phone = "123-456-789",
                    Salary = 5000,
                    DateOfBirth = new DateTime(1990, 1, 1),
                    EmploymentDate = new DateTime(2021, 1, 1),
                    MedicalCheckValidUntil = new DateTime(2022, 1, 1)
                }
            };
            var paginatedList = new PaginatedList<EmployeeEntity>(expectedEmployees, 6, pageNumber, pageSize);

            _mockEmployeeRepository.Setup(repository => repository.GetAllEmployeesAsync(pageNumber, pageSize, searchTerm, sortOrder))
                .ReturnsAsync(paginatedList);

            var query = new GetAllEmployeesQuery(pageNumber, pageSize, searchTerm, sortOrder);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(result.IsFailure);
            Assert.IsNull(result.Error);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(expectedEmployees.Count(), result.Value.Items.Count());
            _mockEmployeeRepository.Verify(repository => repository.GetAllEmployeesAsync(pageNumber, pageSize, searchTerm, sortOrder), Times.Once);
        }

        [TestMethod]
        public async Task Handle_ReturnsSuccessfulResult_WhenNoEmployeesFound()
        {
            // Arrange
            const int pageNumber = 1;
            const int pageSize = 10;
            var expectedEmployees = new List<EmployeeEntity>();
            var paginatedList = new PaginatedList<EmployeeEntity>(expectedEmployees, 0, pageNumber, pageSize);

            _mockEmployeeRepository.Setup(repository => repository.GetAllEmployeesAsync(pageNumber, pageSize, null, null))
                .ReturnsAsync(paginatedList);

            var query = new GetAllEmployeesQuery(pageNumber, pageSize, null, null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(result.IsFailure);
            Assert.IsNull(result.Error);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(expectedEmployees.Count(), result.Value.Items.Count());
            _mockEmployeeRepository.Verify(repository => repository.GetAllEmployeesAsync(pageNumber, pageSize, null, null), Times.Once);
        }
    }
}
