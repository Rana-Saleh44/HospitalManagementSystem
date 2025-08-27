namespace HospitalManagement.Domain
{
    abstract class MedicalStaff : Person
    {
        public string EmployeeNumber { get; }
        public string Department { get; }

        protected MedicalStaff(int id, string name, int age, string employeeNumber, string department)
            : base(id, name, age)
        {
            EmployeeNumber = employeeNumber;
            Department = department;
        }

        public abstract string PerformDuty();
    }
}
