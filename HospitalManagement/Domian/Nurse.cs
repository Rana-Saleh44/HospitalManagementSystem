namespace HospitalManagement.Domain
{
    class Nurse : MedicalStaff
    {
        public Nurse(int id, string name, int age, string employeeNumber, string department)
            : base(id, name, age, employeeNumber, department) { }

        public override string PerformDuty()
            => $"{Name} RN (#{EmployeeNumber}, {Department}) provides patient care and monitors vitals.";
    }
}

