using Hospital.Data;
using Hospital.Models;
namespace Hospital
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Patient patient = new Patient()
            {
                Name = "Olga",
                Diagnosis = "Murdarous tendencies"
            };
            Patient patient1 = new Patient()
            {
                Name = "Yuno",
               Diagnosis = "You crazy girl"
            };
            Patient patient2 = new Patient()
            {
                Name = "Hitler",
                Diagnosis = "Its obvious",
                
            };
            Patient patient3 = new Patient()
            {
                Name = "Ivanina",
                Diagnosis = "God complex"
            };
            List<Patient> crazypatients = new List<Patient>() { patient, patient1, patient2, patient3};
            HospitalClass mentalhospital = new HospitalClass()
            {
                Name = "Mental hospital",
                Rooms = 100,
                Patients = crazypatients
            };
            foreach (var item in crazypatients)
            {
                item.Hospital = mentalhospital;
            }
            HospitalContext db = new HospitalContext();
            db.Patients.Add(patient);
            db.Patients.Add(patient1);
            db.Patients.Add(patient2);
            db.Patients.Add(patient3);
            db.Hospitals.Add(mentalhospital);
            db.SaveChanges();
            Console.WriteLine(mentalhospital);*/
            Controller controller = new Controller();
            controller.AddHospital();
            controller.AddPatient();
            controller.DisplayAll();
        }
    }
}
