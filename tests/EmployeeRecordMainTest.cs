namespace EmployeeManagentSystem.tests
{
    using EmployeeManagentSystem.DTOs;
    using EmployeeManagentSystem.Models;
    using EmployeeManagentSystem.Repositories;
    using EmployeeManagentSystem.Services.impl;
    using EmployeeManagentSystem.Utils.enums;
    using System.IO;
    using Xunit;
    using Xunit.Abstractions;

    public class EmployeeRecordMainTest
    {
        private readonly EmployeeRecordServiceImpl employeeRecordService =
            new(new EmployeeRecordRepo());
        private readonly ITestOutputHelper output;

        public EmployeeRecordMainTest(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async Task Records_can_be_written_appended_filtered_updated_and_deleted()
        {
            var filePath = CreateTempFilePath();
            output.WriteLine("CSV CRUD test file: {0}", filePath);

            try
            {
                var manager = CreateEmployeeRecord("manager-1", "Olivia", "Parker");
                var records = new List<EmployeeRecordDTO>
                {
                    CreateEmployeeRecord("1", "John", department: DepartmentEnum.IT, manager: manager),
                    CreateEmployeeRecord("2", "Jane", department: DepartmentEnum.HR)
                };

                await employeeRecordService.WriteEmployeeRecords(filePath, records);
                Assert.Equal(
                    "id,listIndex,firstName,lastName,birthDay,gender,position,salary,department,Manager,EmploymentType",
                    File.ReadLines(filePath).First());
                output.WriteLine("Wrote {0} initial records.", records.Count);
                await employeeRecordService.AppendEmployeeRecords(filePath, new List<EmployeeRecordDTO>
                {
                    CreateEmployeeRecord("3", "Alice", department: DepartmentEnum.HR)
                });
                output.WriteLine("Appended one record.");

                var allRecords = await employeeRecordService.GetEmployeeRecords(filePath);
                output.WriteLine("Read {0} records after append.", allRecords.Count);
                Assert.Equal(3, allRecords.Count);
                var savedManager = Assert.Single(allRecords, record => record.GetId() == "1").GetManager();
                Assert.NotNull(savedManager);
                Assert.Equal(manager.GetId(), savedManager.GetId());
                Assert.Equal(manager.GetFirstName(), savedManager.GetFirstName());

                var hrRecords = await employeeRecordService.GetEmployeeRecordsByFilter(filePath, "department", "HR");
                output.WriteLine("Filter department=HR returned {0} records.", hrRecords.Count);
                Assert.Equal(2, hrRecords.Count);
                Assert.All(hrRecords, record => Assert.Equal(DepartmentEnum.HR, record.GetDepartment()));

                var updatedRecord = new EmployeeRecordModel(
                    CreateEmployeeRecord("2", "Jane Updated", department: DepartmentEnum.HR));
                await employeeRecordService.UpdateEmployeeRecords(filePath, "id", "2", updatedRecord);

                var updatedRecords = await employeeRecordService.GetEmployeeRecords(filePath);
                var updatedName = Assert.Single(updatedRecords, record => record.GetId() == "2").GetFirstName();
                output.WriteLine("Updated id=2 name to: {0}", updatedName);
                Assert.Equal("Jane Updated", updatedName);

                await employeeRecordService.DeleteEmployeeRecords(filePath);
                output.WriteLine("Deleted file: {0}", !File.Exists(filePath));
                Assert.False(File.Exists(filePath));
            }
            finally
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }

        [Fact]
        public async Task Concurrent_appends_to_the_same_file_preserve_every_record()
        {
            var filePath = CreateTempFilePath();
            output.WriteLine("Concurrent append test file: {0}", filePath);

            try
            {
                await employeeRecordService.WriteEmployeeRecords(filePath, new List<EmployeeRecordDTO>
                {
                    CreateEmployeeRecord("initial", "Initial")
                });

                var appendTasks = Enumerable.Range(0, 20)
                    .Select(index => employeeRecordService.AppendEmployeeRecords(
                        filePath,
                        new List<EmployeeRecordDTO>
                        {
                            CreateEmployeeRecord(index.ToString(), $"Employee{index}")
                        }));

                output.WriteLine("Starting {0} concurrent append operations.", 20);
                await Task.WhenAll(appendTasks);

                var records = await employeeRecordService.GetEmployeeRecords(filePath);
                output.WriteLine("Read {0} records after concurrent appends.", records.Count);
                Assert.Equal(21, records.Count);
                var expectedIds = Enumerable.Range(0, 20)
                    .Select(index => index.ToString())
                    .Append("initial")
                    .OrderBy(id => id);
                Assert.Equal(expectedIds, records                .Select(record => record.GetId()).OrderBy(id => id));
            }
            finally
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }

        [Fact]
        public async Task Invalid_filter_name_throws_an_argument_exception()
        {
            var filePath = CreateTempFilePath();

            try
            {
                await employeeRecordService.WriteEmployeeRecords(filePath, new List<EmployeeRecordDTO>
                {
                    CreateEmployeeRecord("1", "John")
                });

                var exception = await Assert.ThrowsAsync<ArgumentException>(
                    () => employeeRecordService.GetEmployeeRecordsByFilter(filePath, "missingProperty", "value"));

                output.WriteLine("Invalid filter rejected with parameter: {0}", exception.ParamName);
                Assert.Equal("filterName", exception.ParamName);
            }
            finally
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }

        [Fact]
        public void Abstract_employee_dtos_can_be_json_round_tripped()
        {
            var manager = CreateEmployeeRecord("manager-2", "Olivia", "Parker");
            var employee = CreateEmployeeRecord("7", "Noah", "Quinn", manager: manager);
            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            };
            options.Converters.Add(new EmployeeRecordDTOJsonConverter());

            var json = System.Text.Json.JsonSerializer.Serialize(
                new List<EmployeeRecordDTO> { employee },
                options);
            var restoredRecords = System.Text.Json.JsonSerializer.Deserialize<List<EmployeeRecordDTO>>(json, options);

            var restoredEmployee = Assert.IsType<EmployeeRecordModel>(Assert.Single(restoredRecords!));
            var restoredManager = Assert.IsType<EmployeeRecordModel>(restoredEmployee.GetManager());
            Assert.Equal(manager.GetFirstName(), restoredManager.GetFirstName());
            output.WriteLine("JSON round-tripped employee and manager: {0}, {1}",
                restoredEmployee.GetFirstName(),
                restoredManager.GetFirstName());
        }

        [Fact]
        public void Employee_and_manager_models_report_expected_details()
        {
            var manager = CreateEmployeeRecord("4", "Olivia", "Parker");
            var employee = new EmployeeRecordModel(CreateEmployeeRecord(
                "5",
                "Noah",
                "Quinn",
                manager: manager,
                employmentType: EmployeeTypeEnum.Contract));

            output.WriteLine("Employee report: {0}", employee.ReportToManager());
            Assert.Equal("Noah Quinn", employee.GetFullName());
            Assert.Equal("Noah Quinn reports to Olivia Parker (4) as a Contract employee.", employee.ReportToManager());
            Assert.Equal(0m, employee.CalculateAnnualSalary());

            var employeeWithoutManager = new EmployeeRecordModel(CreateEmployeeRecord("6", "Mia", "Reed"));
            output.WriteLine("Employee without manager: {0}", employeeWithoutManager.ReportToManager());
            Assert.Equal("Mia Reed does not have an assigned manager.", employeeWithoutManager.ReportToManager());

            var managerModel = new ManagerRecordModel(manager);
            output.WriteLine("Manager report: {0}", managerModel.ReportToManager());
            Assert.Equal("Manager: Olivia Parker", managerModel.GetFullName());
            Assert.Equal("Olivia Parker is a manager and does not report to another manager.", managerModel.ReportToManager());
            Assert.Equal(0m, managerModel.CalculateAnnualSalary());
        }

        [Fact]
        public void Dynamic_binding_uses_the_runtime_employee_type()
        {
            dynamic employee = CreateEmployeeRecord("7", "Noah", "Quinn");
            dynamic manager = new ManagerRecordModel(CreateEmployeeRecord("8", "Olivia", "Parker"));

            Assert.Equal("Noah Quinn", employee.GetFullName());
            Assert.Equal("Manager: Olivia Parker", manager.GetFullName());
        }

        private static string CreateTempFilePath()
        {
            return Path.Combine(Path.GetTempPath(), $"employee-record-{Guid.NewGuid():N}.csv");
        }

        private static EmployeeRecordDTO CreateEmployeeRecord(
            string id,
            string firstName,
            string lastName = "",
            DepartmentEnum department = DepartmentEnum.Sales,
            EmployeeRecordDTO? manager = null,
            EmployeeTypeEnum employmentType = EmployeeTypeEnum.Temporary)
        {
            return new EmployeeRecordModel(id, firstName, lastName, department, manager, employmentType);
        }
    }
}
