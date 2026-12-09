using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Policlinic
{
    [Table("patients")]
    internal class Patient
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("birth_year")]
        public short BirthYear { get; set; }

        // Один пацієнт -> багато прийомів
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
