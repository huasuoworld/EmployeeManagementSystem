namespace EmployeeManagentSystem.Repositories
{
    using EmployeeManagentSystem.Utils;
    using EmployeeManagentSystem.DTOs;
    using EmployeeManagentSystem.Models;
    public class EmployeeRecordRepo
    {
        private readonly CSVFileOperationThreadPool fileOperationThreadPool = new(5);

        public Task<List<EmployeeRecordDTO>> GetEmployeeRecords(string filePath)
        {
            return fileOperationThreadPool.ExecuteAsync(
                filePath,
                async () => (await CSVFileUtil.ReadCSVFileAsync<EmployeeRecordModel>(filePath).ConfigureAwait(false))
                    .Cast<EmployeeRecordDTO>()
                    .ToList());
        }
       
        public Task<List<EmployeeRecordDTO>> GetEmployeeRecordsByFilter(string filePath, string filterName, string filterValue)
        {
            return fileOperationThreadPool.ExecuteAsync(filePath, async () =>
            {
                if (!File.Exists(filePath))
                {
                    return new List<EmployeeRecordDTO>();
                }

                if (string.IsNullOrEmpty(filterName) || string.IsNullOrEmpty(filterValue))
                {
                    return (await CSVFileUtil.ReadCSVFileAsync<EmployeeRecordModel>(filePath).ConfigureAwait(false))
                        .Cast<EmployeeRecordDTO>()
                        .ToList();
                }

                return (await CSVFileUtil.ReadCSVFileWithFilterAsync<EmployeeRecordModel, string>(
                        filePath,
                        filterName,
                        filterValue)
                    .ConfigureAwait(false))
                    .Cast<EmployeeRecordDTO>()
                    .ToList();
            });
        }

        public Task WriteEmployeeRecords(string filePath, List<EmployeeRecordDTO> records)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentNullException.ThrowIfNull(records);

            return fileOperationThreadPool.ExecuteAsync(
                filePath,
                () => Task.Run(() =>
                {
                    var employeeRecords = records.Select(ToEmployeeRecordModel).ToList();
                    CSVFileUtil.WriteCSVFile(filePath, employeeRecords);
                }));
        }

        public Task AppendEmployeeRecords(string filePath, List<EmployeeRecordDTO> records)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentNullException.ThrowIfNull(records);

            return fileOperationThreadPool.ExecuteAsync(
                filePath,
                () => Task.Run(() =>
                {
                    var employeeRecords = records.Select(ToEmployeeRecordModel).ToList();
                    CSVFileUtil.AppendCSVFile(filePath, employeeRecords);
                }));
        }

        public Task DeleteEmployeeRecords(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            return fileOperationThreadPool.ExecuteAsync(
                filePath,
                () => Task.Run(() => CSVFileUtil.DeleteCSVFile(filePath)));
        }

        public Task UpdateEmployeeRecords(string filePath, string filterName, string filterValue, EmployeeRecordDTO updatedRecord)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentException.ThrowIfNullOrWhiteSpace(filterName);
            ArgumentNullException.ThrowIfNull(filterValue);
            ArgumentNullException.ThrowIfNull(updatedRecord);

            return fileOperationThreadPool.ExecuteAsync(
                filePath,
                () => Task.Run(() =>
                {
                    var employeeRecord = ToEmployeeRecordModel(updatedRecord);
                    CSVFileUtil.UpdateCSVFile<EmployeeRecordModel, string>(
                        filePath,
                        filterName,
                        filterValue,
                        employeeRecord);
                }));
        }

        private static EmployeeRecordModel ToEmployeeRecordModel(EmployeeRecordDTO record)
        {
            ArgumentNullException.ThrowIfNull(record);
            ValidateManagerHierarchy(
                record,
                new HashSet<EmployeeRecordDTO>(ReferenceEqualityComparer.Instance));
            return new EmployeeRecordModel(record);
        }

        private static void ValidateManagerHierarchy(
            EmployeeRecordDTO record,
            HashSet<EmployeeRecordDTO> ancestors)
        {
            if (!ancestors.Add(record))
            {
                throw new InvalidOperationException("The manager hierarchy contains a cycle.");
            }

            try
            {
                var manager = record.GetManager();
                if (manager is not null)
                {
                    ValidateManagerHierarchy(manager, ancestors);
                }
            }
            finally
            {
                ancestors.Remove(record);
            }
        }
    }
}