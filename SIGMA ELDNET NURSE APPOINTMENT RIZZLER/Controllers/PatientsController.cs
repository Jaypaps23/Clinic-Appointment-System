using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class PatientsController : Controller
    {
        //Temporary patient records
        private static List<Patient> patients = new List<Patient>
        {
            new Patient
            {
                pt_id = 1,
                pt_fname = "Rizzler",
                pt_lname = "Lore",
                pt_contact_number = "0917-000-0003"
            },
            new Patient
            {
                pt_id = 2,
                pt_fname = "Ivana",
                pt_lname = "Alawi",
                pt_contact_number = "0917-000-0004"
            },
            new Patient
            {
                pt_id = 3,
                pt_fname = "Juan",
                pt_lname = "Carlos",
                pt_contact_number = "0917-000-0005"
            }
        };

        private static int nextId = 4;

        //display patient
        public IActionResult Index()
        {
            return View("~/Views/AdminMas/AdminPatients.cshtml", patients);
        }

        //add patient
        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            patient.pt_id = nextId++;

            patients.Add(patient);

            return RedirectToAction("Index");
        }

        //edit patient
        [HttpPost]
        public IActionResult Edit(Patient updatedPatient)
        {
            var patient = patients.FirstOrDefault(p => p.pt_id == updatedPatient.pt_id);

            if (patient == null)
                return NotFound();

            patient.pt_fname = updatedPatient.pt_fname;
            patient.pt_lname = updatedPatient.pt_lname;
            patient.pt_contact_number = updatedPatient.pt_contact_number;

            return RedirectToAction("Index");
        }

        //delete patiient
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var patient = patients.FirstOrDefault(p => p.pt_id == id);

            if (patient == null)
                return NotFound();

            patients.Remove(patient);

            return RedirectToAction("Index");
        }
    }
}//since wala pay database kani pa lang ako gehimo sa, so ang CRUD kay ge JS nalang nako for now ₍^. .^₎⟆