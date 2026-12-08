namespace EmployeeManagentSystem.Controller
{
    using Microsoft.AspNetCore.Mvc;
    using EmployeeManagentSystem.DTOs;
    using EmployeeManagentSystem.Services;
    
    public class EmployeeRecordController : ControllerBase
    {
        private readonly EmployeeRecordService _employeeRecordService;

        public EmployeeRecordController(EmployeeRecordService employeeRecordService)
        {
            _employeeRecordService = employeeRecordService;
        }

        [HttpGet("records")]
        public async Task<List<EmployeeRecordDTO>> GetEmployeeRecords([FromQuery] string filePath)
        {
            return await _employeeRecordService.GetEmployeeRecords(filePath);
        }

        [HttpGet("records/filter")]
        public async Task<List<EmployeeRecordDTO>> GetEmployeeRecordsByFilter([FromQuery] string filePath, [FromQuery] string filterName, [FromQuery] string filterValue)
        {
            return await _employeeRecordService.GetEmployeeRecordsByFilter(filePath, filterName, filterValue);
        }

        [HttpPost("records/write")]
        public async Task WriteEmployeeRecords([FromQuery] string filePath, [FromBody] List<EmployeeRecordDTO> records)
        {
            await _employeeRecordService.WriteEmployeeRecords(filePath, records);
        }

        [HttpPost("records/append")]
        public async Task AppendEmployeeRecords([FromQuery] string filePath, [FromBody] List<EmployeeRecordDTO> records)
        {
            await _employeeRecordService.AppendEmployeeRecords(filePath, records);
        }

        [HttpDelete("records")]
        public async Task DeleteEmployeeRecords([FromQuery] string filePath)
        {
            await _employeeRecordService.DeleteEmployeeRecords(filePath);
        }

        [HttpPut("records/update")]
        public async Task UpdateEmployeeRecords([FromQuery] string filePath, [FromQuery] string filterName, [FromQuery] string filterValue, [FromBody] EmployeeRecordDTO updatedRecord)
        {
            await _employeeRecordService.UpdateEmployeeRecords(filePath, filterName, filterValue, updatedRecord);
        }
    }
}