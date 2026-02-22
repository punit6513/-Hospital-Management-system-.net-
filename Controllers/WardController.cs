using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class WardController : Controller
    {
        // Static in-memory data
        private static List<Ward> _wards = new List<Ward>
        {
            new Ward { WardNumber = "W001", WardType = "General Ward", BedAvailability = 5 },
            new Ward { WardNumber = "W002", WardType = "ICU", BedAvailability = 2 },
            new Ward { WardNumber = "W003", WardType = "Pediatric Ward", BedAvailability = 8 },
            new Ward { WardNumber = "W004", WardType = "Maternity Ward", BedAvailability = 4 },
            new Ward { WardNumber = "W005", WardType = "Surgical Ward", BedAvailability = 3 }
        };

        public IActionResult List()
        {
            return View(_wards);
        }
    }

    public class Ward
    {
        public string WardNumber { get; set; } = "";
        public string WardType { get; set; } = "";
        public int BedAvailability { get; set; }
    }
}
