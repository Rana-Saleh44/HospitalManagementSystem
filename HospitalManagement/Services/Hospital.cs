using HospitalManagement.Domain;
using System.Collections.Generic;
using System.Linq;

namespace HospitalManagement.Services
{
    class Hospital
    {
        private readonly List<Doctor> _doctors = new();
        private readonly List<Nurse> _nurses = new();
        private readonly List<Patient> _patients = new();

        private int _nextPersonId = 1;
        private int NextId() => _nextPersonId++;

        public Doctor AddDoctor(string name, int age, string employeeNumber, string department, string specialty)
        {
            var d = new Doctor(NextId(), name, age, employeeNumber, department, specialty);
            _doctors.Add(d);
            return d;
        }

        public Nurse AddNurse(string name, int age, string employeeNumber, string department)
        {
            var n = new Nurse(NextId(), name, age, employeeNumber, department);
            _nurses.Add(n);
            return n;
        }

        public Patient AdmitPatient(string name, int age, string medicalHistory)
        {
            var p = new Patient(NextId(), name, age, medicalHistory);
            _patients.Add(p);
            return p;
        }

        public IEnumerable<MedicalStaff> GetAllStaff()
            => _doctors.Cast<MedicalStaff>().Concat(_nurses);

        public IEnumerable<Patient> GetAllPatients() => _patients;

        public IEnumerable<string> MorningRounds()
            => GetAllStaff().Select(s => s.PerformDuty());
    }
}
