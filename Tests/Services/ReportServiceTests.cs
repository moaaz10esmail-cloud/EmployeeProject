using BaseLibrary.Entites;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Services.Implementations;
using Xunit;

namespace EmployeeWebProject.Tests.Services
{
    public class ReportServiceTests : IDisposable
    {
        private readonly EmployeeDbContext _context;
        private readonly ReportService _service;

        public ReportServiceTests()
        {
            var options = new DbContextOptionsBuilder<EmployeeDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new EmployeeDbContext(options);
            _service = new ReportService(_context);

            SeedTestData();
        }

        private void SeedTestData()
        {
            var branch = new Branch { Id = 1, Name = "Main Branch" };
            var town = new Town { Id = 1, Name = "Downtown" };
            var vacationType = new VacationType { Id = 1, Name = "Annual Leave" };
            var overtimeType = new OverTimeType { Id = 1, Name = "Weekend" };
            var sanctionType = new SanctionType { Id = 1, Name = "Warning" };

            _context.Branches.Add(branch);
            _context.Towns.Add(town);
            _context.VacationTypes.Add(vacationType);
            _context.OverTimeTypes.Add(overtimeType);
            _context.SanctionTypes.Add(sanctionType);

            var employee = new Employee
            {
                Id = 1,
                CivilId = "123456",
                FileNumber = "F001",
                FullName = "Test Employee",
                JobName = "Developer",
                Address = "Test Address",
                TelephoneNumber = "555-1234",
                BranchId = 1,
                TownId = 1
            };

            _context.Employees.Add(employee);

            _context.Vacations.Add(new Vacation
            {
                Id = 1,
                EmployeeId = 1,
                StartDate = DateTime.Now.AddDays(-10),
                NumberOfDays = 5,
                VacationTypeId = 1,
                CivilId = "123456",
                FileNumber = "F001"
            });

            _context.OverTimes.Add(new OverTime
            {
                Id = 1,
                EmployeeId = 1,
                StartDate = DateTime.Now.AddDays(-5),
                EndDate = DateTime.Now.AddDays(-3),
                OverTimeTypeId = 1,
                CivilId = "123456",
                FileNumber = "F001"
            });

            _context.Sanctions.Add(new Sanction
            {
                Id = 1,
                EmployeeId = 1,
                Date = DateTime.Now.AddDays(-2),
                Punishment = "Verbal Warning",
                PunishmentDate = DateTime.Now.AddDays(-1),
                SanctionTypeId = 1
            });

            _context.SaveChanges();
        }

        [Fact]
        public async Task GetEmployeeSummaryAsync_ReturnsCorrectData()
        {
            // Act
            var result = await _service.GetEmployeeSummaryAsync();

            // Assert
            Assert.NotNull(result);
            dynamic summary = result;
            Assert.Equal(1, summary.TotalEmployees);
        }

        [Fact]
        public async Task GetOvertimeReportAsync_ReturnsOvertimeData()
        {
            // Act
            var result = await _service.GetOvertimeReportAsync();

            // Assert
            Assert.NotNull(result);
            dynamic report = result;
            Assert.True(report.TotalOvertimeDays >= 0);
        }

        [Fact]
        public async Task GetVacationBalanceAsync_ReturnsVacationData()
        {
            // Act
            var result = await _service.GetVacationBalanceAsync();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task ExportEmployeesToCsvAsync_ReturnsCsvData()
        {
            // Act
            var result = await _service.ExportEmployeesToCsvAsync();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Length > 0);

            var csv = System.Text.Encoding.UTF8.GetString(result);
            Assert.Contains("CivilId", csv);
            Assert.Contains("Test Employee", csv);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
