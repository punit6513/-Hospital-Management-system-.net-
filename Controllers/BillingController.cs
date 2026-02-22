using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class BillingController : Controller
    {
        // Static in-memory data
        private static List<Billing> _billings = new List<Billing>
        {
            new Billing { BillId = "BIL001", PatientName = "John Smith", ConsultationCharges = 500, MedicineCharges = 250, TotalAmount = 750 },
            new Billing { BillId = "BIL002", PatientName = "Emily Davis", ConsultationCharges = 750, MedicineCharges = 450, TotalAmount = 1200 },
            new Billing { BillId = "BIL003", PatientName = "Robert Wilson", ConsultationCharges = 1000, MedicineCharges = 800, TotalAmount = 1800 },
            new Billing { BillId = "BIL004", PatientName = "Maria Garcia", ConsultationCharges = 600, MedicineCharges = 350, TotalAmount = 950 },
            new Billing { BillId = "BIL005", PatientName = "James Brown", ConsultationCharges = 800, MedicineCharges = 600, TotalAmount = 1400 }
        };

        public IActionResult List()
        {
            return View(_billings);
        }
    }

    public class Billing
    {
        public string BillId { get; set; } = "";
        public string PatientName { get; set; } = "";
        public decimal ConsultationCharges { get; set; }
        public decimal MedicineCharges { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
