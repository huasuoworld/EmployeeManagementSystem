namespace EmployeeManagentSystem.Services
{
    using EmployeeManagentSystem.DTOs;
    public interface EmployeeRecordService
    {
        public Task<List<EmployeeRecordDTO>> GetEmployeeRecords(string filePath);
        public Task<List<EmployeeRecordDTO>> GetEmployeeRecordsByFilter(string filePath, string filterName, string filterValue);
        public Task WriteEmployeeRecords(string filePath, List<EmployeeRecordDTO> records);
        public Task AppendEmployeeRecords(string filePath, List<EmployeeRecordDTO> records);
        public Task DeleteEmployeeRecords(string filePath);
        public Task UpdateEmployeeRecords(string filePath, string filterName, string filterValue, EmployeeRecordDTO updatedRecord);
        
    }
}