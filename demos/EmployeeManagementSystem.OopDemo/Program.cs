namespace EmployeeManagementSystem.OopDemo
{
    using EmployeeManagentSystem.DTOs;
    using EmployeeManagentSystem.Models;
    using EmployeeManagentSystem.Repositories;
    using EmployeeManagentSystem.Services;
    using EmployeeManagentSystem.Services.impl;
    using EmployeeManagentSystem.Utils.enums;

    public static class Program
    {
        public static async Task Main()
        {
            var manager = new ManagerRecordModel(
                new EmployeeRecordModel("manager-1", "Olivia", "Parker", DepartmentEnum.HR));
            var employee = new EmployeeRecordModel(
                "employee-1",
                "Noah",
                "Quinn",
                DepartmentEnum.IT,
                manager);

            Console.WriteLine("1. Inheritance");
            Console.WriteLine($"Manager model: {manager.GetFullName()}");

            Console.WriteLine("2. Encapsulation");
            Console.WriteLine($"Read through the public accessor: {employee.GetId()}");
            Console.WriteLine("DTO properties have private setters; construction uses a model constructor.");

            EmployeeRecordService service = new EmployeeRecordServiceImpl(new EmployeeRecordRepo());
            Console.WriteLine("3. Abstraction");
            Console.WriteLine($"Service contract: {typeof(EmployeeRecordService).Name}");

            Console.WriteLine("4. Dynamic and static binding");
            EmployeeRecordModel baseTypedManager = manager;
            Console.WriteLine($"Compile-time overload: {DescribeBinding(baseTypedManager)}");
            Console.WriteLine($"Virtual dispatch: {baseTypedManager.GetFullName()}");
            dynamic dynamicManager = manager;
            Console.WriteLine($"Dynamic call: {dynamicManager.GetFullName()}");

            var mainCsvPath = CreateTempCsvPath();
            var parallelCsvPaths = Enumerable.Range(1, 4)
                .Select(_ => CreateTempCsvPath())
                .ToList();
            var allPaths = parallelCsvPaths.Append(mainCsvPath).ToList();

            try
            {
                await service.WriteEmployeeRecords(
                    mainCsvPath,
                    new List<EmployeeRecordDTO> { employee });

                Console.WriteLine("5. Exception handling");
                try
                {
                    await service.GetEmployeeRecordsByFilter(mainCsvPath, "unknownProperty", "value");
                    throw new InvalidOperationException("Expected an invalid-filter exception.");
                }
                catch (ArgumentException exception)
                {
                    Console.WriteLine($"Invalid filter was caught: {exception.ParamName}");
                }

                Console.WriteLine("6. Multithreading");
                var parallelWrites = parallelCsvPaths
                    .Select((path, index) => service.WriteEmployeeRecords(
                        path,
                        new List<EmployeeRecordDTO>
                        {
                            new EmployeeRecordModel($"parallel-{index}", $"Employee{index}")
                        }));
                await Task.WhenAll(parallelWrites);

                var parallelReadResults = await Task.WhenAll(
                    parallelCsvPaths.Select(path => service.GetEmployeeRecords(path)));
                Console.WriteLine(
                    $"Thread-pool writes to {parallelReadResults.Length} separate CSV files completed; " +
                    $"{parallelReadResults.Sum(records => records.Count)} records were read back.");
            }
            finally
            {
                foreach (var path in allPaths)
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }
            }
        }

        private static string DescribeBinding(EmployeeRecordModel employee) =>
            "EmployeeRecordModel overload selected";

        private static string DescribeBinding(ManagerRecordModel manager) =>
            "ManagerRecordModel overload selected";

        private static string CreateTempCsvPath() =>
            Path.Combine(Path.GetTempPath(), $"oop-demo-{Guid.NewGuid():N}.csv");
    }
}
