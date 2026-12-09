using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Policlinic
{
    [Table("appointments")]
    internal class Appointment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("doctor_id")]
        public int DoctorId { get; set; }

        [Column("patient_id")]
        public int PatientId { get; set; }

        [Required]
        [Column("appointment_date", TypeName = "timestamp without time zone")]
        public DateTime AppointmentDate { get; set; }

        // NULL: вартість ще не визначена
        [Column("cost", TypeName = "numeric(8,2)")]
        public decimal? Cost { get; set; }

        [ForeignKey(nameof(DoctorId))]
        public Doctor Doctor { get; set; } = null!;

        [ForeignKey(nameof(PatientId))]
        public Patient Patient { get; set; } = null!;
    }
}
