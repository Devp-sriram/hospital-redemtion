using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hospital_redemtion.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentID {  get; set; }

        [ForeignKey("DoctorID")]
        public int DoctorID { get; set; }
        public virtual Doctor Doctor { get; set; }

        [ForeignKey("PatientID")]
        public int PatientID { get; set; }
        public virtual Patient Patient { get; set; }

        public DateOnly AppointmentDate {  get; set; }

        public TimeOnly AppointmentTime { get; set; }

        public string? Status  { get; set; }
    }
}
