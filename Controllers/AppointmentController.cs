using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class AppointmentController : Controller
    {
        // Static in-memory data
        private static List<Appointment> _appointments = new List<Appointment>
        {
            new Appointment { AppointmentId = "APT001", PatientName = "John Smith", DoctorName = "Dr. Sarah Johnson", Date = "2024-01-15", Time = "09:00 AM" },
            new Appointment { AppointmentId = "APT002", PatientName = "Emily Davis", DoctorName = "Dr. Michael Chen", Date = "2024-01-15", Time = "10:30 AM" },
            new Appointment { AppointmentId = "APT003", PatientName = "Robert Wilson", DoctorName = "Dr. Emily Brown", Date = "2024-01-16", Time = "02:00 PM" },
            new Appointment { AppointmentId = "APT004", PatientName = "Maria Garcia", DoctorName = "Dr. Sarah Johnson", Date = "2024-01-16", Time = "03:30 PM" },
            new Appointment { AppointmentId = "APT005", PatientName = "James Brown", DoctorName = "Dr. David Lee", Date = "2024-01-17", Time = "11:00 AM" }
        };

        public IActionResult List()
        {
            return View(_appointments);
        }
    }

    public class Appointment
    {
        public string AppointmentId { get; set; } = "";
        public string PatientName { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public string Date { get; set; } = "";
        public string Time { get; set; } = "";
    }
}
