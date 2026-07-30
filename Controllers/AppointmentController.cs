using hospital_redemtion.data;
using hospital_redemtion.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace hospital_redemtion.Controllers
{
    [Route("api/[controller]")]
    public class AppointmentController : Controller
    {
        private readonly identity identity;
        private readonly IConfiguration configuration;

        public AppointmentController(identity identity , IConfiguration configuration)
        {
            this.identity = identity;
            this.configuration = configuration;
        }

        [HttpGet("getDoctor")]
        public IActionResult getDoctor(int id)
        {

            if (id == 0)
            {
                return StatusCode(400, new
                {
                    message = "Id need to get doctor"
                }
                );
            }

            SqlConnection conn = new SqlConnection(configuration.GetConnectionString("dbserver"));
            SqlCommand cmd = new SqlCommand("dbo.getDoctor", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);

            SqlDataAdapter sql = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            sql.Fill(ds);

            var value = ds.Tables[0];

            return Ok(new
            {
                status = 200,
                value
            });
        }

        [HttpGet("GetAllDoctor")]
        public IActionResult GetAllDoctor(int id)
        {
            // var doctors = identity.Appointment.GroupBy(a => a.DoctorID).Select(a=> new { DoctorID = a.Key , Count = a.Count() });
            var doctors = from doctor in identity.Doctors
                          join appointments in identity.Appointment
                          on doctor.DoctorID equals appointments.DoctorID
                          // into busyDoctors
                          // from doc in busyDoctors.DefaultIfEmpty()
                           select new { doctor , appointments };

            return Ok(new
            {
                status = 200,
                doctors
            });
        }

        [HttpGet("getFreeDoctor")]
        public IActionResult getFreeDoctor([FromBody] dynamic date)
        {
            DateOnly target = date;
            var doctors = identity.Doctors.Where(doctor => !identity.Appointment.Any(appoint => appoint.DoctorID != doctor.DoctorID));

                          //doctor.DoctorID != (from appointment in identity.Appointment
                          //                          where appointment.DoctorID != doctor.DoctorID && appointment.AppointmentDate == target
                          //                          select appointment.DoctorID
                          //                           )



            return Ok();
        }
        // GET: AppointmentController
        public ActionResult Index()
        {
            return View();
        }

        // GET: AppointmentController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AppointmentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AppointmentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AppointmentController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AppointmentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AppointmentController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AppointmentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
