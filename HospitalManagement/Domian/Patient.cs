namespace HospitalManagement.Domain
{
    class Patient : Person
    {
        public string MedicalHistory { get; }

        public Patient(int id, string name, int age, string medicalHistory)
            : base(id, name, age)
        {
            MedicalHistory = medicalHistory;
        }
    }
}
