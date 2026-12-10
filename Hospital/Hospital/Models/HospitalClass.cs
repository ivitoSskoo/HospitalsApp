using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Models
{
    public class HospitalClass
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name {  get; set; }
        [Required]
        public int Rooms { get; set; }
        public List<Patient> Patients { get; set; } = new List<Patient>();
        public Patient? Patient { get; set; }
        public HospitalClass()
        {
            
        }
        public override string ToString()
        {
            return $"Hospital name: {Name}\nRooms count: {Rooms}\nPatients: {string.Join("\n", Patients.ToList())}";
        }
    }
}
