using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        public string Diagnosis { get; set; }
        public HospitalClass? Hospital { get; set; }
        public Patient()
        {
            
        }
        public override string ToString()
        {
            return $"Name: {Name}\nDiagnosis: {Diagnosis}";
        }
    }
}
