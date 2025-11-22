using BaseLibrary.Entites;
using BaseLibrary.DTOs;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Services.Implementations;
using Xunit;

namespace EmployeeWebProject.Tests.Services
{
    public class EmployeeServiceTests : IDisposable
    {
        private readonly EmployeeDbContext _context;
        private readonly EmployeeService _service;

        public EmployeeServiceTests()
        {
            var options = new DbContextOptionsBuilder<EmployeeDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new EmployeeDbContext(options);
            _service = new EmployeeService(_context);

            SeedTestData();
        }

        private void SeedTestData()
        {
            var branch = new Branch { Id = 1, Name = "Test Branch" };
            var town = new Town { Id = 1, Name = "Test Town" };

            _context.Branches.Add(branch);
            _context.Towns.Add(town);

            _context.Employees.AddRange(
                new Employee
                {
                    Id = 1,
                    CivilId = "123456",
                    FileNumber = "F001",
                    FullName = "John Doe",
                    JobName = "Developer",
                    Address = "123 Main St",
                    TelephoneNumber = "555-1234",
                    BranchId = 1,
                    TownId = 1
                },
                new Employee
                {
                    Id = 2,
                    CivilId = "789012",
                    FileNumber = "F002",
                    FullName = "Jane Smith",
                    JobName = "Manager",
                    Address = "456 Oak Ave",
                    TelephoneNumber = "555-5678",
                    BranchId = 1,
                    TownId = 1
                }
            );

            _context.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsPagedResults()
        {
            // Act
            var result = await _service.GetAllAsync(1, 10);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task GetAllAsync_WithSearchTerm_FiltersResults()
        {
            // Act
            var result = await _service.GetAllAsync(1, 10, "John");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
            Assert.Equal("John Doe", result.Items[0].FullName);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsEmployee()
        {
            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John Doe", result.FullName);
            Assert.Equal("123456", result.CivilId);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _service.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_ValidEmployee_CreatesSuccessfully()
        {
            // Arrange
            var newEmployee = new EmployeeDto
            {
                CivilId = "999999",
                FileNumber = "F003",
                FullName = "Bob Johnson",
                JobName = "Analyst",
                Address = "789 Elm St",
                TelephoneNumber = "555-9999",
                BranchId = 1,
                TownId = 1
            };

            // Act
            var result = await _service.CreateAsync(newEmployee);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("Bob Johnson", result.FullName);

            var dbEmployee = await _context.Employees.FindAsync(result.Id);
            Assert.NotNull(dbEmployee);
        }

        [Fact]
        public async Task UpdateAsync_ExistingEmployee_UpdatesSuccessfully()
        {
            // Arrange
            var updateDto = new EmployeeDto
            {
                Id = 1,
                CivilId = "123456",
                FileNumber = "F001",
                FullName = "John Doe Updated",
                JobName = "Senior Developer",
                Address = "123 Main St",
                TelephoneNumber = "555-1234",
                BranchId = 1,
                TownId = 1
            };

            // Act
            var result = await _service.UpdateAsync(updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John Doe Updated", result.FullName);
            Assert.Equal("Senior Developer", result.JobName);

            var dbEmployee = await _context.Employees.FindAsync(1);
            Assert.Equal("John Doe Updated", dbEmployee!.FullName);
        }

        [Fact]
        public async Task DeleteAsync_ExistingEmployee_DeletesSuccessfully()
        {
            // Act
            var result = await _service.DeleteAsync(1);

            // Assert
            Assert.True(result);

            var dbEmployee = await _context.Employees.FindAsync(1);
            Assert.Null(dbEmployee);
        }

        [Fact]
        public async Task DeleteAsync_NonExistingEmployee_ReturnsFalse()
        {
            // Act
            var result = await _service.DeleteAsync(999);

            // Assert
            Assert.False(result);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
