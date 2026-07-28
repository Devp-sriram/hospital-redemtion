using System.ComponentModel.DataAnnotations;

namespace hospital_redemtion.Models
{
    public class Patient
    {
        [Key]
        public int PatientID { get; set; }

        public string? PatientName { get; set; }

        public string? Gender { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public bool IsActive { get; set; }


    }
}
