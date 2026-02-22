using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class PrescriptionController : Controller
    {
        // Static in-memory data
        private static List<Prescription> _prescriptions = new List<Prescription>
        {
            new Prescription { PatientName = "John Smith", PrescribedMedicines = "Amoxicillin 500mg, Paracetamol 500mg", Dosage = "3 times daily", Duration = "7 days" },
            new Prescription { PatientName = "Emily Davis", PrescribedMedicines = "Metformin 500mg, Glipizide 5mg", Dosage = "2 times daily", Duration = "30 days" },
            new Prescription { PatientName = "Robert Wilson", PrescribedMedicines = "Aspirin 75mg, Atorvastatin 20mg", Dosage = "1 time daily", Duration = "90 days" },
            new Prescription { PatientName = "Maria Garcia", PrescribedMedicines = "Omeprazole 20mg, Domperidone 10mg", Dosage = "2 times daily", Duration = "14 days" },
            new Prescription { PatientName = "James Brown", PrescribedMedicines = "Cetirizine 10mg, Montelukast 10mg", Dosage = "1 time daily", Duration = "30 days" }
        };

        public IActionResult List()
        {
            return View(_prescriptions);
        }
    }

    public class Prescription
    {
        public string PatientName { get; set; } = "";
        public string PrescribedMedicines { get; set; } = "";
        public string Dosage { get; set; } = "";
        public string Duration { get; set; } = "";
    }
}
