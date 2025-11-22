using System.Text;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Services.Contracts;

namespace ServerLibrary.Services.Implementations
{
    /// <summary>
    /// Implementation of report service
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly EmployeeDbContext _context;

        public ReportService(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<object> GetEmployeeSummaryAsync()
        {
            var totalEmployees = await _context.Employees.CountAsync();
            var employeesByBranch = await _context.Employees
                .GroupBy(e => e.Branch!.Name)
                .Select(g => new { Branch = g.Key, Count = g.Count() })
                .ToListAsync();

            var employeesByTown = await _context.Employees
                .GroupBy(e => e.Town!.Name)
                .Select(g => new { Town = g.Key, Count = g.Count() })
                .ToListAsync();

            return new
            {
                TotalEmployees = totalEmployees,
                ByBranch = employeesByBranch,
                ByTown = employeesByTown
            };
        }

        public async Task<object> GetOvertimeReportAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.OverTimes
                .Include(o => o.Employee)
                .Include(o => o.OverTimeType)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(o => o.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.EndDate <= endDate.Value);

            var overtimeRecords = await query
                .Select(o => new
                {
                    EmployeeName = o.Employee!.FullName,
                    o.StartDate,
                    o.EndDate,
                    o.NumberOfDays,
                    OvertimeType = o.OverTimeType!.Name
                })
                .ToListAsync();

            var totalDays = overtimeRecords.Sum(o => o.NumberOfDays);
            var byEmployee = overtimeRecords
                .GroupBy(o => o.EmployeeName)
                .Select(g => new { Employee = g.Key, TotalDays = g.Sum(x => x.NumberOfDays) })
                .OrderByDescending(x => x.TotalDays)
                .ToList();

            return new
            {
                TotalOvertimeDays = totalDays,
                Records = overtimeRecords,
                ByEmployee = byEmployee
            };
        }

        public async Task<object> GetVacationBalanceAsync(int? employeeId = null)
        {
            var query = _context.Vacations
                .Include(v => v.Employee)
                .Include(v => v.VacationType)
                .AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(v => v.EmployeeId == employeeId.Value);

            var vacations = await query
                .Select(v => new
                {
                    EmployeeName = v.Employee!.FullName,
                    v.StartDate,
                    v.NumberOfDays,
                    VacationType = v.VacationType!.Name
                })
                .ToListAsync();

            var byEmployee = vacations
                .GroupBy(v => v.EmployeeName)
                .Select(g => new
                {
                    Employee = g.Key,
                    TotalDays = g.Sum(x => x.NumberOfDays),
                    VacationCount = g.Count()
                })
                .ToList();

            return new
            {
                Vacations = vacations,
                ByEmployee = byEmployee
            };
        }

        public async Task<object> GetSanctionReportAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Sanctions
                .Include(s => s.Employee)
                .Include(s => s.SanctionType)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(s => s.Date <= endDate.Value);

            var sanctions = await query
                .Select(s => new
                {
                    EmployeeName = s.Employee!.FullName,
                    s.Date,
                    s.Punishment,
                    s.PunishmentDate,
                    SanctionType = s.SanctionType!.Name
                })
                .ToListAsync();

            var byEmployee = sanctions
                .GroupBy(s => s.EmployeeName)
                .Select(g => new { Employee = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            return new
            {
                TotalSanctions = sanctions.Count,
                Sanctions = sanctions,
                ByEmployee = byEmployee
            };
        }

        public async Task<byte[]> ExportEmployeesToCsvAsync()
        {
            var employees = await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Town)
                .AsNoTracking()
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("CivilId,FileNumber,FullName,JobName,Address,TelephoneNumber,Branch,Town");

            foreach (var emp in employees)
            {
                csv.AppendLine($"\"{emp.CivilId}\",\"{emp.FileNumber}\",\"{emp.FullName}\",\"{emp.JobName}\",\"{emp.Address}\",\"{emp.TelephoneNumber}\",\"{emp.Branch?.Name}\",\"{emp.Town?.Name}\"");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportOvertimeToCsvAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.OverTimes
                .Include(o => o.Employee)
                .Include(o => o.OverTimeType)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(o => o.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.EndDate <= endDate.Value);

            var overtimes = await query.AsNoTracking().ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Employee,StartDate,EndDate,NumberOfDays,OvertimeType");

            foreach (var ot in overtimes)
            {
                csv.AppendLine($"\"{ot.Employee?.FullName}\",\"{ot.StartDate:yyyy-MM-dd}\",\"{ot.EndDate:yyyy-MM-dd}\",{ot.NumberOfDays},\"{ot.OverTimeType?.Name}\"");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }
    }
}
