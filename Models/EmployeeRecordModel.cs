namespace EmployeeManagentSystem.Models
{
    using CsvHelper.Configuration.Attributes;
    using EmployeeManagentSystem.DTOs;
    using EmployeeManagentSystem.Utils.enums;
    public class EmployeeRecordModel : EmployeeRecordDTO
    {
        public string id { get => GetId(); private set => SetId(value); }
        public int listIndex { get => GetListIndex(); private set => SetListIndex(value); }
        public string firstName { get => GetFirstName(); private set => SetFirstName(value); }
        public string lastName { get => GetLastName(); private set => SetLastName(value); }
        public DateOnly birthDay { get => GetBirthDay(); private set => SetBirthDay(value); }
        public string gender { get => GetGender(); private set => SetGender(value); }
        public string position { get => GetPosition(); private set => SetPosition(value); }
        public decimal salary { get => GetSalary(); private set => SetSalary(value); }
        public DepartmentEnum department { get => GetDepartment(); private set => SetDepartment(value); }

        [TypeConverter(typeof(EmployeeRecordDTOCsvTypeConverter))]
        public EmployeeRecordDTO? Manager { get => GetManager(); private set => SetManager(value); }

        public EmployeeTypeEnum EmploymentType
        {
            get => GetEmploymentType();
            private set => SetEmploymentType(value);
        }

        public EmployeeRecordModel()
        {
        }

        // Constructor to initialize EmployeeRecordModel from EmployeeRecordDTO
        public EmployeeRecordModel(EmployeeRecordDTO employeeRecordDTO)
        {
            SetId(employeeRecordDTO.GetId());
            SetListIndex(employeeRecordDTO.GetListIndex());
            SetFirstName(employeeRecordDTO.GetFirstName());
            SetLastName(employeeRecordDTO.GetLastName());
            SetBirthDay(employeeRecordDTO.GetBirthDay());
            SetGender(employeeRecordDTO.GetGender());
            SetPosition(employeeRecordDTO.GetPosition());
            SetSalary(employeeRecordDTO.GetSalary());
            SetDepartment(employeeRecordDTO.GetDepartment());
            SetManager(employeeRecordDTO.GetManager());
            SetEmploymentType(employeeRecordDTO.GetEmploymentType());
        }

        public EmployeeRecordModel(
            string id,
            string firstName,
            string lastName = "",
            DepartmentEnum department = DepartmentEnum.Sales,
            EmployeeRecordDTO? manager = null,
            EmployeeTypeEnum employmentType = EmployeeTypeEnum.Temporary)
        {
            SetId(id);
            SetFirstName(firstName);
            SetLastName(lastName);
            SetDepartment(department);
            SetManager(manager);
            SetEmploymentType(employmentType);
        }

        public virtual string GetFullName()
        {
            return $"{GetFirstName()} {GetLastName()}";
        }

        public virtual decimal CalculateAnnualSalary()
        {
            return GetSalary() * 12;
        }

        public virtual string ReportToManager()
        {
            var manager = GetManager();
            if (manager is null)
            {
                return $"{GetFirstName()} {GetLastName()} does not have an assigned manager.";
            }

            return $"{GetFirstName()} {GetLastName()} reports to {manager.GetFirstName()} {manager.GetLastName()} ({manager.GetId()}) as a {GetEmploymentType()} employee.";
        }
    }
}