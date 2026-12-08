namespace EmployeeManagentSystem.DTOs
{
    using CsvHelper.Configuration.Attributes;
    using EmployeeManagentSystem.Utils.enums;

    public abstract class EmployeeRecordDTO
    {
        private string id { get; set; } = string.Empty;
        private int listIndex { get; set; } = -1;
        private string firstName { get; set; } = string.Empty;
        private string lastName { get; set; } = string.Empty;
        private DateOnly birthDay { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        private string gender { get; set; } = string.Empty;
        private string position { get; set; } = string.Empty;
        private decimal salary { get; set; } = 0;
        private DepartmentEnum department { get; set; } = DepartmentEnum.Sales;
        // public string expenseCategory { get; set; } = string.Empty;
        [TypeConverter(typeof(EmployeeRecordDTOCsvTypeConverter))]
        private EmployeeRecordDTO? Manager { get; set; }
        private EmployeeTypeEnum EmploymentType { get; set; } = EmployeeTypeEnum.Temporary;

        public string GetId() => id;
        internal void SetId(string value) => id = value;

        public int GetListIndex() => listIndex;
        internal void SetListIndex(int value) => listIndex = value;

        public string GetFirstName() => firstName;
        internal void SetFirstName(string value) => firstName = value;

        public string GetLastName() => lastName;
        internal void SetLastName(string value) => lastName = value;

        public DateOnly GetBirthDay() => birthDay;
        internal void SetBirthDay(DateOnly value) => birthDay = value;

        public string GetGender() => gender;
        internal void SetGender(string value) => gender = value;

        public string GetPosition() => position;
        internal void SetPosition(string value) => position = value;

        public decimal GetSalary() => salary;
        internal void SetSalary(decimal value) => salary = value;

        public DepartmentEnum GetDepartment() => department;
        internal void SetDepartment(DepartmentEnum value) => department = value;

        public EmployeeRecordDTO? GetManager() => Manager;
        internal void SetManager(EmployeeRecordDTO? value) => Manager = value;

        public EmployeeTypeEnum GetEmploymentType() => EmploymentType;
        internal void SetEmploymentType(EmployeeTypeEnum value) => EmploymentType = value;
    }
}
