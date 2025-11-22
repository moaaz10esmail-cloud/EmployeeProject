using BaseLibrary.DTOs;

namespace ServerLibrary.Services.Contracts
{
    /// <summary>
    /// Service interface for employee operations
    /// </summary>
    public interface IEmployeeService
    {
        Task<PagedResult<EmployeeDto>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm = null);
        Task<EmployeeDto?> GetByIdAsync(int id);
        Task<EmployeeDto> CreateAsync(EmployeeDto employeeDto);
        Task<EmployeeDto> UpdateAsync(EmployeeDto employeeDto);
        Task<bool> DeleteAsync(int id);
        Task<List<EmployeeDto>> GetByBranchAsync(int branchId);
    }
}
