using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Data;
using Hospital.Models;

namespace Hospital
{
    class Controller
    {
        private readonly List<HospitalClass> hospitals;
        private HospitalContext context;
        public void AddHospital()
        {
            Console.WriteLine("Enter hospital type:");
            string type = Console.ReadLine();
            if (string.IsNullOrEmpty(type))
            {
                Console.WriteLine("Type cant be null or empty!");
                return;
            }
            Console.WriteLine("Enter how many rooms:");
            int rooms = int.Parse(Console.ReadLine());
            HospitalClass hospital = new HospitalClass()
            {
                Name = type,
                Rooms = rooms,
                Patients = new List<Patient>()
            };
            Console.WriteLine("Hospital created! Hospital id: " + hospital.Id);
            hospitals.Add(hospital);
            context.Hospitals.Add(hospital);
            context.SaveChanges();
        }
        public void AddPatient()
        {
            Console.WriteLine($"Choose hospital id:");
            int id = int.Parse(Console.ReadLine());
            if (hospitals.Any(i => i.Id == id) == false)
            {
                Console.WriteLine("No hospital found!");
                return;
            }
            Console.WriteLine("Patient name: ");
            string name = Console.ReadLine();
            if(string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Name cant be null or empty!");
                return;
            }
            Console.WriteLine("Diagnosis:");
            string diagnosis = Console.ReadLine();
            if (string.IsNullOrEmpty(diagnosis))
            {
                Console.WriteLine("Diagnosis cant be null or empty!");
                return;
            }
            Patient patient = new Patient()
            {
                Name = name,
                Diagnosis = diagnosis,
                Hospital = hospitals.Find(i => i.Id == id)
            };
            hospitals.Find(i => i.Id == id).Patients.Add(patient);
            Console.WriteLine($"Added patient {patient}"); Console.WriteLine("Hospital: " + hospitals.Find(i => i.Id == id));
            context.Patients.Add(patient);
            context.SaveChanges();
        }
        public void ReleasePatient()
        {
            Console.WriteLine($"Choose hospital id:");
            int id = int.Parse(Console.ReadLine());
            if (hospitals.Any(i => i.Id == id) == false)
            {
                Console.WriteLine("No hospital found!");
                return;
            }
            Console.WriteLine("Choose patient id: ");
            int pid = int.Parse(Console.ReadLine());
            if (hospitals.Any(i => i.Patients.Any(p => p.Id == pid)) == false)
            {
                Console.WriteLine("No patient found!");
                return;
            }
            Console.WriteLine($"Released patient: {hospitals.Find(h => h.Id == id).Patients.Find(p => p.Id == pid)}");
            hospitals.Find(h => h.Id == id).Patients.Remove(hospitals.Find(h => h.Id == id).Patients.Find(p => p.Id == pid));
            context.Patients.Remove(hospitals.Find(h => h.Id == id).Patients.Find(p => p.Id == pid));
            context.SaveChanges();
        }
        public void DisplayAll()
        {
            foreach (var i in hospitals)
            {
                Console.WriteLine(i);
            }
        }
    }
}
