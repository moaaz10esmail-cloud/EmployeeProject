using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerLibrary.Services.Contracts;

namespace Server.Controllers
{
    /// <summary>
    /// Controller for reporting and analytics
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        /// <summary>
        /// Get employee summary statistics
        /// </summary>
        /// <returns>Employee statistics grouped by branch and town</returns>
        [HttpGet("employee-summary")]
        public async Task<IActionResult> GetEmployeeSummary()
        {
            var result = await _reportService.GetEmployeeSummaryAsync();
            return Ok(result);
        }

        /// <summary>
        /// Get overtime report
        /// </summary>
        /// <param name="startDate">Optional start date filter</param>
        /// <param name="endDate">Optional end date filter</param>
        /// <returns>Overtime statistics and records</returns>
        [HttpGet("overtime")]
        public async Task<IActionResult> GetOvertimeReport([FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            var result = await _reportService.GetOvertimeReportAsync(startDate, endDate);
            return Ok(result);
        }

        /// <summary>
        /// Get vacation balance report
        /// </summary>
        /// <param name="employeeId">Optional employee ID filter</param>
        /// <returns>Vacation balance by employee</returns>
        [HttpGet("vacation-balance")]
        public async Task<IActionResult> GetVacationBalance([FromQuery] int? employeeId = null)
        {
            var result = await _reportService.GetVacationBalanceAsync(employeeId);
            return Ok(result);
        }

        /// <summary>
        /// Get sanction report
        /// </summary>
        /// <param name="startDate">Optional start date filter</param>
        /// <param name="endDate">Optional end date filter</param>
        /// <returns>Sanction statistics and records</returns>
        [HttpGet("sanctions")]
        public async Task<IActionResult> GetSanctionReport([FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            var result = await _reportService.GetSanctionReportAsync(startDate, endDate);
            return Ok(result);
        }

        /// <summary>
        /// Export employees to CSV
        /// </summary>
        /// <returns>CSV file of all employees</returns>
        [HttpGet("export/employees")]
        public async Task<IActionResult> ExportEmployees()
        {
            var csvData = await _reportService.ExportEmployeesToCsvAsync();
            return File(csvData, "text/csv", $"employees_{DateTime.Now:yyyyMMdd}.csv");
        }

        /// <summary>
        /// Export overtime records to CSV
        /// </summary>
        /// <param name="startDate">Optional start date filter</param>
        /// <param name="endDate">Optional end date filter</param>
        /// <returns>CSV file of overtime records</returns>
        [HttpGet("export/overtime")]
        public async Task<IActionResult> ExportOvertime([FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            var csvData = await _reportService.ExportOvertimeToCsvAsync(startDate, endDate);
            return File(csvData, "text/csv", $"overtime_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}
