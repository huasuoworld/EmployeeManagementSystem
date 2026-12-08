namespace EmployeeManagentSystem.Services.impl
{
    using EmployeeManagentSystem.DTOs;
    using EmployeeManagentSystem.Repositories;
    public class EmployeeRecordServiceImpl : EmployeeRecordService
    {
        private readonly EmployeeRecordRepo _employeeRecordRepo;

        public EmployeeRecordServiceImpl(EmployeeRecordRepo employeeRecordRepo)
        {
            _employeeRecordRepo = employeeRecordRepo;
        }

        public Task<List<EmployeeRecordDTO>> GetEmployeeRecords(string filePath) =>
            _employeeRecordRepo.GetEmployeeRecords(filePath);

        public Task<List<EmployeeRecordDTO>> GetEmployeeRecordsByFilter(string filePath, string filterName, string filterValue) =>
            _employeeRecordRepo.GetEmployeeRecordsByFilter(filePath, filterName, filterValue);

        public Task WriteEmployeeRecords(string filePath, List<EmployeeRecordDTO> records) =>
            _employeeRecordRepo.WriteEmployeeRecords(filePath, records);

        public Task AppendEmployeeRecords(string filePath, List<EmployeeRecordDTO> records) =>
            _employeeRecordRepo.AppendEmployeeRecords(filePath, records);

        public Task DeleteEmployeeRecords(string filePath) =>
            _employeeRecordRepo.DeleteEmployeeRecords(filePath);

        public Task UpdateEmployeeRecords(string filePath, string filterName, string filterValue, EmployeeRecordDTO updatedRecord) =>
            _employeeRecordRepo.UpdateEmployeeRecords(filePath, filterName, filterValue, updatedRecord);
    }
}