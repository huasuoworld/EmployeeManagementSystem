namespace EmployeeManagentSystem.Models
{
    using EmployeeManagentSystem.DTOs;
    public class ManagerRecordModel: EmployeeRecordModel
    {
        public ManagerRecordModel(EmployeeRecordDTO employeeRecordDTO) : base(employeeRecordDTO)
        {
        }

        public override string GetFullName()
        {
            return $"Manager: {GetFirstName()} {GetLastName()}";
        }

        public override decimal CalculateAnnualSalary()
        {
            // Assuming managers have a different salary calculation, for example, a 10% bonus on their base salary
            return GetSalary() * 12 * 1.10m;
        }

        public override string ReportToManager()
        {
            // Managers report to themselves or have a different reporting structure
            return $"{GetFirstName()} {GetLastName()} is a manager and does not report to another manager.";
        }
    }
}