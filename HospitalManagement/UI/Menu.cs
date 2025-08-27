using HospitalManagement.Services;
using HospitalManagement.Domain;
using System;
using System.Linq;

namespace HospitalManagement.UI
{
    class Menu
    {
        private readonly Hospital _hospital = new();

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("\n=== Hospital Management System ===");
                Console.WriteLine("1) Add Doctor");
                Console.WriteLine("2) Add Nurse");
                Console.WriteLine("3) List All Staff");
                Console.WriteLine("4) Admit Patient");
                Console.WriteLine("5) List All Patients");
                Console.WriteLine("6) Morning Rounds");
                Console.WriteLine("0) Exit");
                Console.Write("Choose: ");

                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": AddDoctorFlow(); break;
                    case "2": AddNurseFlow(); break;
                    case "3": ListStaffFlow(); break;
                    case "4": AdmitPatientFlow(); break;
                    case "5": ListPatientsFlow(); break;
                    case "6": MorningRoundsFlow(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        private void AddDoctorFlow()
        {
            string name = ReadNonEmpty("Doctor Name: ");
            int age = ReadInt("Age: ");
            string emp = ReadNonEmpty("Employee Number: ");
            string dept = ReadNonEmpty("Department: ");
            string spec = ReadNonEmpty("Specialty: ");

            var d = _hospital.AddDoctor(name, age, emp, dept, spec);
            Console.WriteLine($"Added Doctor Id={d.Id}, {d.Name}.");
        }

        private void AddNurseFlow()
        {
            string name = ReadNonEmpty("Nurse Name: ");
            int age = ReadInt("Age: ");
            string emp = ReadNonEmpty("Employee Number: ");
            string dept = ReadNonEmpty("Department: ");

            var n = _hospital.AddNurse(name, age, emp, dept);
            Console.WriteLine($"Added Nurse Id={n.Id}, {n.Name}.");
        }

        private void ListStaffFlow()
        {
            var staff = _hospital.GetAllStaff().ToList();
            if (!staff.Any())
            {
                Console.WriteLine("No staff found.");
                return;
            }

            Console.WriteLine("-- All Medical Staff --");
            foreach (var s in staff)
            {
                if (s is Doctor d)
                    Console.WriteLine($"[Doctor] Id={d.Id} | {d.Name}, {d.Age} yrs | Emp#{d.EmployeeNumber} | Dept={d.Department} | Specialty={d.Specialty}");
                else if (s is Nurse n)
                    Console.WriteLine($"[Nurse ] Id={n.Id} | {n.Name}, {n.Age} yrs | Emp#{n.EmployeeNumber} | Dept={n.Department}");
            }
        }

        private void AdmitPatientFlow()
        {
            string name = ReadNonEmpty("Patient Name: ");
            int age = ReadInt("Age: ");
            string history = ReadNonEmpty("Medical History: ");

            var p = _hospital.AdmitPatient(name, age, history);
            Console.WriteLine($"Admitted Patient Id={p.Id}, {p.Name}.");
        }

        private void ListPatientsFlow()
        {
            var pts = _hospital.GetAllPatients().ToList();
            if (!pts.Any())
            {
                Console.WriteLine("No patients found.");
                return;
            }

            Console.WriteLine("-- All Patients --");
            foreach (var p in pts)
                Console.WriteLine($"Id={p.Id} | {p.Name}, {p.Age} yrs | History: {p.MedicalHistory}");
        }

        private void MorningRoundsFlow()
        {
            Console.WriteLine("-- Morning Rounds --");
            foreach (var msg in _hospital.MorningRounds())
                Console.WriteLine(msg);
        }

        // === Helpers ===
        private int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out int value) && value >= 0)
                    return value;

                Console.WriteLine("Please enter a valid non-negative integer.");
            }
        }

        private string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s))
                    return s.Trim();

                Console.WriteLine("This field is required.");
            }
        }
    }
}
