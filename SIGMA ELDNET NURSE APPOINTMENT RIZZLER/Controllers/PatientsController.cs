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
                Pt_id = 1,
                Pt_fname = "Lexi",
                Pt_lname = "Lore",
                Pt_contact_number = "0917-000-0003"
            },
            new Patient
            {
                Pt_id = 2,
                Pt_fname = "Ivana",
                Pt_lname = "Alawi",
                Pt_contact_number = "0917-000-0004"
            },
            new Patient
            {
                Pt_id = 3,
                Pt_fname = "Juan",
                Pt_lname = "Carlos",
                Pt_contact_number = "0917-000-0005"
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
            patient.Pt_id = nextId++;

            patients.Add(patient);

            return RedirectToAction("Index");
        }

        //edit patient
        [HttpPost]
        public IActionResult Edit(Patient updatedPatient)
        {
            var patient = patients.FirstOrDefault(p => p.Pt_id == updatedPatient.Pt_id);

            if (patient == null)
                return NotFound();

            patient.Pt_fname = updatedPatient.Pt_fname;
            patient.Pt_lname = updatedPatient.Pt_lname;
            patient.Pt_contact_number = updatedPatient.Pt_contact_number;

            return RedirectToAction("Index");
        }

        //delete patiient
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var patient = patients.FirstOrDefault(p => p.Pt_id == id);

            if (patient == null)
                return NotFound();

            patients.Remove(patient);

            return RedirectToAction("Index");
        }
    }
}//since wala pay database kani pa lang ako gehimo sa, so ang CRUD kay ge JS nalang nako for now ₍^. .^₎⟆