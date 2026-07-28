using hospital_redemtion.Models;
using Microsoft.EntityFrameworkCore;

namespace hospital_redemtion.data
{
    public class identity:DbContext
    {
        public identity(DbContextOptions<identity> options): base(options){ 
            
        }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointment { get; set; }
    }
}
