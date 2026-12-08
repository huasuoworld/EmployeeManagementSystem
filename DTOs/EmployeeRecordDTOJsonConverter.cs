namespace EmployeeManagentSystem.DTOs
{
    using CsvHelper;
    using CsvHelper.Configuration;
    using CsvHelper.TypeConversion;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using EmployeeManagentSystem.Models;

    public sealed class EmployeeRecordDTOJsonConverter : JsonConverter<EmployeeRecordDTO>
    {
        public override EmployeeRecordDTO Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new JsonException("The employee record JSON must be an object.");
            }

            var model = new EmployeeRecordModel();
            if (TryGetProperty(root, "id", options, out var property))
            {
                model.SetId(property.Deserialize<string>(options) ?? string.Empty);
            }

            if (TryGetProperty(root, "listIndex", options, out property))
            {
                model.SetListIndex(property.Deserialize<int>(options));
            }

            if (TryGetProperty(root, "firstName", options, out property))
            {
                model.SetFirstName(property.Deserialize<string>(options) ?? string.Empty);
            }

            if (TryGetProperty(root, "lastName", options, out property))
            {
                model.SetLastName(property.Deserialize<string>(options) ?? string.Empty);
            }

            if (TryGetProperty(root, "birthDay", options, out property))
            {
                model.SetBirthDay(property.Deserialize<DateOnly>(options));
            }

            if (TryGetProperty(root, "gender", options, out property))
            {
                model.SetGender(property.Deserialize<string>(options) ?? string.Empty);
            }

            if (TryGetProperty(root, "position", options, out property))
            {
                model.SetPosition(property.Deserialize<string>(options) ?? string.Empty);
            }

            if (TryGetProperty(root, "salary", options, out property))
            {
                model.SetSalary(property.Deserialize<decimal>(options));
            }

            if (TryGetProperty(root, "department", options, out property))
            {
                model.SetDepartment(property.Deserialize<EmployeeManagentSystem.Utils.enums.DepartmentEnum>(options));
            }

            if (TryGetProperty(root, "Manager", options, out property))
            {
                model.SetManager(property.ValueKind == JsonValueKind.Null
                    ? null
                    : JsonSerializer.Deserialize<EmployeeRecordDTO>(property.GetRawText(), options));
            }

            if (TryGetProperty(root, "EmploymentType", options, out property))
            {
                model.SetEmploymentType(property.Deserialize<EmployeeManagentSystem.Utils.enums.EmployeeTypeEnum>(options));
            }

            return model;
        }

        public override void Write(
            Utf8JsonWriter writer,
            EmployeeRecordDTO value,
            JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            WriteValue(writer, "id", value.GetId(), options);
            WriteValue(writer, "listIndex", value.GetListIndex(), options);
            WriteValue(writer, "firstName", value.GetFirstName(), options);
            WriteValue(writer, "lastName", value.GetLastName(), options);
            WriteValue(writer, "birthDay", value.GetBirthDay(), options);
            WriteValue(writer, "gender", value.GetGender(), options);
            WriteValue(writer, "position", value.GetPosition(), options);
            WriteValue(writer, "salary", value.GetSalary(), options);
            WriteValue(writer, "department", value.GetDepartment(), options);
            WriteValue(writer, "Manager", value.GetManager(), options);
            WriteValue(writer, "EmploymentType", value.GetEmploymentType(), options);
            writer.WriteEndObject();
        }

        private static bool TryGetProperty(
            JsonElement element,
            string propertyName,
            JsonSerializerOptions options,
            out JsonElement value)
        {
            var jsonName = options.PropertyNamingPolicy?.ConvertName(propertyName) ?? propertyName;
            if (element.TryGetProperty(jsonName, out value))
            {
                return true;
            }

            if (options.PropertyNameCaseInsensitive)
            {
                foreach (var property in element.EnumerateObject())
                {
                    if (string.Equals(property.Name, jsonName, StringComparison.OrdinalIgnoreCase))
                    {
                        value = property.Value;
                        return true;
                    }
                }
            }

            value = default;
            return false;
        }

        private static void WriteValue<T>(
            Utf8JsonWriter writer,
            string propertyName,
            T value,
            JsonSerializerOptions options)
        {
            var jsonName = options.PropertyNamingPolicy?.ConvertName(propertyName) ?? propertyName;
            writer.WritePropertyName(jsonName);
            JsonSerializer.Serialize(writer, value, options);
        }
    }

    public sealed class EmployeeRecordDTOCsvTypeConverter : DefaultTypeConverter
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            Converters = { new EmployeeRecordDTOJsonConverter() }
        };

        public override object? ConvertFromString(
            string? text,
            IReaderRow row,
            MemberMapData memberMapData)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            return JsonSerializer.Deserialize<EmployeeRecordDTO>(text, SerializerOptions)
                ?? throw new JsonException("The manager data in the CSV record is invalid.");
        }

        public override string ConvertToString(
            object? value,
            IWriterRow row,
            MemberMapData memberMapData)
        {
            return value is null
                ? string.Empty
                : JsonSerializer.Serialize(value, value.GetType(), SerializerOptions);
        }
    }
}
