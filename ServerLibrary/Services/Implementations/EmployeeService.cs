using BaseLibrary.Entites;
using BaseLibrary.DTOs;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Services.Contracts;

namespace ServerLibrary.Services.Implementations
{
    /// <summary>
    /// Implementation of employee service
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeDbContext _context;

        public EmployeeService(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<EmployeeDto>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm = null)
        {
            var query = _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Town)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e => 
                    e.FullName!.Contains(searchTerm) || 
                    e.CivilId!.Contains(searchTerm) ||
                    e.FileNumber!.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync();
            
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    CivilId = e.CivilId!,
                    FileNumber = e.FileNumber!,
                    FullName = e.FullName!,
                    JobName = e.JobName!,
                    Address = e.Address!,
                    TelephoneNumber = e.TelephoneNumber!,
                    Photo = e.Photo,
                    Other = e.Other,
                    BranchId = e.BranchId,
                    BranchName = e.Branch!.Name,
                    TownId = e.TownId,
                    TownName = e.Town!.Name
                })
                .ToListAsync();

            return new PagedResult<EmployeeDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Town)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return null;

            return new EmployeeDto
            {
                Id = employee.Id,
                CivilId = employee.CivilId!,
                FileNumber = employee.FileNumber!,
                FullName = employee.FullName!,
                JobName = employee.JobName!,
                Address = employee.Address!,
                TelephoneNumber = employee.TelephoneNumber!,
                Photo = employee.Photo,
                Other = employee.Other,
                BranchId = employee.BranchId,
                BranchName = employee.Branch!.Name,
                TownId = employee.TownId,
                TownName = employee.Town!.Name
            };
        }

        public async Task<EmployeeDto> CreateAsync(EmployeeDto employeeDto)
        {
            var employee = new Employee
            {
                CivilId = employeeDto.CivilId,
                FileNumber = employeeDto.FileNumber,
                FullName = employeeDto.FullName,
                JobName = employeeDto.JobName,
                Address = employeeDto.Address,
                TelephoneNumber = employeeDto.TelephoneNumber,
                Photo = employeeDto.Photo,
                Other = employeeDto.Other,
                BranchId = employeeDto.BranchId,
                TownId = employeeDto.TownId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            employeeDto.Id = employee.Id;
            return employeeDto;
        }

        public async Task<EmployeeDto> UpdateAsync(EmployeeDto employeeDto)
        {
            var employee = await _context.Employees.FindAsync(employeeDto.Id);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeDto.Id} not found");

            employee.CivilId = employeeDto.CivilId;
            employee.FileNumber = employeeDto.FileNumber;
            employee.FullName = employeeDto.FullName;
            employee.JobName = employeeDto.JobName;
            employee.Address = employeeDto.Address;
            employee.TelephoneNumber = employeeDto.TelephoneNumber;
            employee.Photo = employeeDto.Photo;
            employee.Other = employeeDto.Other;
            employee.BranchId = employeeDto.BranchId;
            employee.TownId = employeeDto.TownId;

            await _context.SaveChangesAsync();
            return employeeDto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<EmployeeDto>> GetByBranchAsync(int branchId)
        {
            return await _context.Employees
                .Include(e => e.Branch)
                .Include(e => e.Town)
                .Where(e => e.BranchId == branchId)
                .AsNoTracking()
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    CivilId = e.CivilId!,
                    FileNumber = e.FileNumber!,
                    FullName = e.FullName!,
                    JobName = e.JobName!,
                    Address = e.Address!,
                    TelephoneNumber = e.TelephoneNumber!,
                    Photo = e.Photo,
                    Other = e.Other,
                    BranchId = e.BranchId,
                    BranchName = e.Branch!.Name,
                    TownId = e.TownId,
                    TownName = e.Town!.Name
                })
                .ToListAsync();
        }
    }
}
