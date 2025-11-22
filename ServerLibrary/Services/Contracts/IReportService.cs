namespace ServerLibrary.Services.Contracts
{
    /// <summary>
    /// Service interface for reporting operations
    /// </summary>
    public interface IReportService
    {
        Task<object> GetEmployeeSummaryAsync();
        Task<object> GetOvertimeReportAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<object> GetVacationBalanceAsync(int? employeeId = null);
        Task<object> GetSanctionReportAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<byte[]> ExportEmployeesToCsvAsync();
        Task<byte[]> ExportOvertimeToCsvAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}
