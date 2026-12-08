namespace EmployeeManagentSystem.Utils
{
    using System.Globalization;
    using System.Reflection;
    using CsvHelper;
    using CsvHelper.Configuration;
    using EmployeeManagentSystem.Models;

    public class CSVFileUtil
    {
        public static async Task<List<TOutput>> ReadCSVFileAsync<TOutput>(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            using var reader = CreateReader(filePath);
            using var csv = new CsvReader(reader, CreateConfiguration(typeof(TOutput)));
            var records = new List<TOutput>();
            await foreach (var record in csv.GetRecordsAsync<TOutput>().ConfigureAwait(false))
            {
                records.Add(record);
            }

            return records;
        }

        public static async Task<List<TOutput>> ReadCSVFileWithFilterAsync<TOutput, TInput>(
            string filePath,
            string filterName,
            TInput filterValue)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentException.ThrowIfNullOrWhiteSpace(filterName);
            ArgumentNullException.ThrowIfNull(filterValue);

            var filterProperty = GetFilterProperty<TOutput>(filterName);
            using var reader = CreateReader(filePath);
            using var csv = new CsvReader(reader, CreateConfiguration(typeof(TOutput)));
            var records = new List<TOutput>();

            await foreach (var record in csv.GetRecordsAsync<TOutput>().ConfigureAwait(false))
            {
                if (MatchesFilter(record, filterProperty, filterValue))
                {
                    records.Add(record);
                }
            }

            return records;
        }

        public static void WriteCSVFile<TInput>(string filePath, List<TInput> records)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentNullException.ThrowIfNull(records);

            using var writer = new StreamWriter(filePath, false, new System.Text.UTF8Encoding(true));
            using var csv = new CsvWriter(writer, CreateConfiguration(typeof(TInput)));
            csv.WriteRecords(records);
        }

        public static void AppendCSVFile<TInput>(string filePath, List<TInput> records)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentNullException.ThrowIfNull(records);

            var fileAlreadyHasRecords = File.Exists(filePath) && new FileInfo(filePath).Length > 0;
            var configuration = CreateConfiguration(typeof(TInput));
            configuration.HasHeaderRecord = !fileAlreadyHasRecords;
            using var writer = new StreamWriter(filePath, true, new System.Text.UTF8Encoding(true));
            using var csv = new CsvWriter(writer, configuration);
            csv.WriteRecords(records);
        }

        public static void DeleteCSVFile(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        public static void UpdateCSVFile<TOutput, TInput>(
            string filePath,
            string filterName,
            TInput filterValue,
            TOutput updatedRecord)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentException.ThrowIfNullOrWhiteSpace(filterName);
            ArgumentNullException.ThrowIfNull(filterValue);
            ArgumentNullException.ThrowIfNull(updatedRecord);

            var filterProperty = GetFilterProperty<TOutput>(filterName);
            var records = ReadCSVRecords<TOutput>(filePath);
            var recordIndex = records.FindIndex(record => MatchesFilter(record, filterProperty, filterValue));
            if (recordIndex >= 0)
            {
                records[recordIndex] = updatedRecord;
                WriteCSVFile(filePath, records);
            }
        }

        public static void DeleteRecordFromCSVFile<TOutput, TInput>(
            string filePath,
            string filterName,
            TInput filterValue)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            ArgumentException.ThrowIfNullOrWhiteSpace(filterName);
            ArgumentNullException.ThrowIfNull(filterValue);

            var filterProperty = GetFilterProperty<TOutput>(filterName);
            var records = ReadCSVRecords<TOutput>(filePath);
            records.RemoveAll(record => MatchesFilter(record, filterProperty, filterValue));
            WriteCSVFile(filePath, records);
        }

        private static StreamReader CreateReader(string filePath)
        {
            var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                FileOptions.Asynchronous | FileOptions.SequentialScan);
            return new StreamReader(
                stream,
                new System.Text.UTF8Encoding(true),
                detectEncodingFromByteOrderMarks: true);
        }

        private static List<TOutput> ReadCSVRecords<TOutput>(string filePath)
        {
            using var reader = new StreamReader(filePath, new System.Text.UTF8Encoding(true));
            using var csv = new CsvReader(reader, CreateConfiguration(typeof(TOutput)));
            return csv.GetRecords<TOutput>().ToList();
        }

        private static PropertyInfo GetFilterProperty<TOutput>(string filterName)
        {
            for (var type = typeof(TOutput); type is not null; type = type.BaseType)
            {
                var property = type.GetProperty(
                    filterName,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (property is not null)
                {
                    return property;
                }
            }

            throw new ArgumentException(
                $"'{filterName}' is not a property of {typeof(TOutput).Name}.",
                nameof(filterName));
        }

        private static CsvConfiguration CreateConfiguration(Type recordType)
        {
            var configuration = new CsvConfiguration(CultureInfo.InvariantCulture);
            if (recordType == typeof(EmployeeRecordModel))
            {
                configuration.IncludePrivateMembers = true;
            }

            return configuration;
        }

        private static bool MatchesFilter<TOutput, TInput>(
            TOutput record,
            PropertyInfo filterProperty,
            TInput filterValue)
        {
            var recordValue = record is null ? null : filterProperty.GetValue(record)?.ToString();
            var expectedValue = filterValue is null ? null : filterValue.ToString();
            return string.Equals(recordValue, expectedValue, StringComparison.Ordinal);
        }
    }
}
