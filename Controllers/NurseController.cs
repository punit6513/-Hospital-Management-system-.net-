using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class NurseController : Controller
    {
        // Static in-memory data
        private static List<Nurse> _nurses = new List<Nurse>
        {
            new Nurse { NurseId = "NUR001", Name = "Sarah Miller", AssignedWard = "W001", ShiftTiming = "Morning (6AM - 2PM)" },
            new Nurse { NurseId = "NUR002", Name = "Jennifer Wilson", AssignedWard = "W002", ShiftTiming = "Night (10PM - 6AM)" },
            new Nurse { NurseId = "NUR003", Name = "Michelle Thompson", AssignedWard = "W003", ShiftTiming = "Evening (2PM - 10PM)" },
            new Nurse { NurseId = "NUR004", Name = "Lisa Anderson", AssignedWard = "W001", ShiftTiming = "Night (10PM - 6AM)" },
            new Nurse { NurseId = "NUR005", Name = "Patricia Martinez", AssignedWard = "W004", ShiftTiming = "Morning (6AM - 2PM)" }
        };

        public IActionResult List()
        {
            return View(_nurses);
        }
    }

    public class Nurse
    {
        public string NurseId { get; set; } = "";
        public string Name { get; set; } = "";
        public string AssignedWard { get; set; } = "";
        public string ShiftTiming { get; set; } = "";
    }
}
