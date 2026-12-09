using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Policlinic
{
    [Table("doctors")]
    internal class Doctor
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(60)]
        [Column("specialty")]
        public string Specialty { get; set; } = string.Empty;

        // Один лікар -> багато прийомів
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
