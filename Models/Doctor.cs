using System.ComponentModel.DataAnnotations;

namespace hospital_redemtion.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorID { get; set; }

        public string? DoctorName { get; set; }

        public string? Specialization { get; set; }

        public string? Qualification { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public int Experience { get; set; }

        public int ConsultantionFee { get; set; }

        public bool IsActive { get; set; }

    }
}
