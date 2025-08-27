namespace HospitalManagement.Domain
{
    class Doctor : MedicalStaff
    {
        public string Specialty { get; }

        public Doctor(int id, string name, int age, string employeeNumber, string department, string specialty)
            : base(id, name, age, employeeNumber, department)
        {
            Specialty = specialty;
        }

        public override string PerformDuty()
            => $"Dr. {Name} (#{EmployeeNumber}, {Department}, {Specialty}) diagnoses and plans treatment.";
    }
}
