using AJK_ClinicSystem.Data;
using AJK_ClinicSystem.Models;
using AJK_ClinicSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AJK_ClinicSystem.Controllers
{
    [Authorize(Roles = Roles.Staff + "," + Roles.Doctor + "," + Roles.Patient)]
    public class ConsultationRecordsController : ClinicControllerBase
    {
        public ConsultationRecordsController(ClinicDbContext context) : base(context)
        {
        }

        public IActionResult Index(string? search)
        {
            IQueryable<ConsultationRecord> query = _context.ConsultationRecords
                .Include("Appointment.Patient")
                .Include("Appointment.Doctor");

            if (User.IsInRole(Roles.Patient))
            {
                int patientId = CurrentPatient?.PatientId ?? 0;
                query = query.Where(c => c.Appointment!.PatientId == patientId);
            }
            else if (User.IsInRole(Roles.Doctor))
            {
                int doctorId = CurrentDoctor?.DoctorId ?? 0;
                query = query.Where(c => c.Appointment!.DoctorId == doctorId);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Diagnosis.Contains(search) ||
                                         c.Appointment!.Patient!.FullName.Contains(search) ||
                                         c.Appointment!.Doctor!.FullName.Contains(search));
            }

            ViewData["Search"] = search;
            return View(query.OrderByDescending(c => c.ConsultationDate).ToList());
        }

        public IActionResult Details(int id)
        {
            ConsultationRecord? record = _context.ConsultationRecords
                .Include("Appointment.Patient")
                .Include("Appointment.Doctor")
                .FirstOrDefault(c => c.RecordId == id);

            if (record == null) return NotFound();
            if (!CanView(record)) return Forbid();

            return View(record);
        }

        [HttpGet]
        [Authorize(Roles = Roles.Doctor)]
        public IActionResult Create(int appointmentId)
        {
            Appointment? appointment = _context.Appointments
                .Include(a => a.Patient)
                .FirstOrDefault(a => a.AppointmentId == appointmentId);

            string? problem = CheckCanCreate(appointment);
            if (problem != null || appointment == null)
            {
                TempData["Error"] = problem ?? "Appointment not found.";
                return RedirectToAction("Index", "Appointments");
            }

            var vm = new ConsultationFormViewModel
            {
                AppointmentId = appointment.AppointmentId,
                PatientName = appointment.Patient?.FullName,
                ConsultationDate = DateTime.Today
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Doctor)]
        public IActionResult Create(ConsultationFormViewModel vm)
        {
            Appointment? appointment = _context.Appointments
                .Include(a => a.Patient)
                .FirstOrDefault(a => a.AppointmentId == vm.AppointmentId);

            string? problem = CheckCanCreate(appointment);
            if (problem != null || appointment == null)
            {
                TempData["Error"] = problem ?? "Appointment not found.";
                return RedirectToAction("Index", "Appointments");
            }

            if (vm.ConsultationDate.Date > DateTime.Today)
            {
                ModelState.AddModelError("ConsultationDate", "Consultation date cannot be in the future.");
            }

            if (!ModelState.IsValid)
            {
                vm.PatientName = appointment.Patient?.FullName;
                return View(vm);
            }

            var record = new ConsultationRecord
            {
                AppointmentId = appointment.AppointmentId,
                ConsultationDate = vm.ConsultationDate.Date,
                Diagnosis = vm.Diagnosis,
                TreatmentNotes = vm.TreatmentNotes
            };

            _context.ConsultationRecords.Add(record);

            // BR-6: saving the record marks the appointment as Completed (StatusId = 3)
            appointment.StatusId = AppointmentStatus.CompletedId;

            _context.SaveChanges();

            TempData["Success"] = "Consultation record saved. The appointment is now Completed.";
            return RedirectToAction("Index", "Appointments");
        }

        [HttpGet]
        [Authorize(Roles = Roles.Doctor)]
        public IActionResult Edit(int id)
        {
            ConsultationRecord? record = _context.ConsultationRecords
                .Include("Appointment.Patient")
                .FirstOrDefault(c => c.RecordId == id);

            if (record == null) return NotFound();
            if (!IsTreatingDoctor(record)) return Forbid();

            var vm = new ConsultationFormViewModel
            {
                RecordId = record.RecordId,
                AppointmentId = record.AppointmentId,
                PatientName = record.Appointment?.Patient?.FullName,
                ConsultationDate = record.ConsultationDate,
                Diagnosis = record.Diagnosis,
                TreatmentNotes = record.TreatmentNotes
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Doctor)]
        public IActionResult Edit(ConsultationFormViewModel vm)
        {
            ConsultationRecord? record = _context.ConsultationRecords
                .Include("Appointment.Patient")
                .FirstOrDefault(c => c.RecordId == vm.RecordId);

            if (record == null) return NotFound();
            if (!IsTreatingDoctor(record)) return Forbid();

            if (vm.ConsultationDate.Date > DateTime.Today)
            {
                ModelState.AddModelError("ConsultationDate", "Consultation date cannot be in the future.");
            }

            if (!ModelState.IsValid)
            {
                vm.PatientName = record.Appointment?.Patient?.FullName;
                return View(vm);
            }

            record.ConsultationDate = vm.ConsultationDate.Date;
            record.Diagnosis = vm.Diagnosis;
            record.TreatmentNotes = vm.TreatmentNotes;
            _context.SaveChanges();

            TempData["Success"] = "Consultation record updated.";
            return RedirectToAction(nameof(Details), new { id = record.RecordId });
        }

        private string? CheckCanCreate(Appointment? appointment)
        {
            Doctor? doctor = CurrentDoctor;

            if (appointment == null || doctor == null || appointment.DoctorId != doctor.DoctorId)
            {
                return "You can only record consultations for your own appointments.";
            }

            if (appointment.StatusId != AppointmentStatus.ApprovedId)
            {
                return "A consultation can only be recorded for an approved appointment.";
            }

            if (_context.ConsultationRecords.Any(c => c.AppointmentId == appointment.AppointmentId))
            {
                return "This appointment already has a consultation record.";
            }

            return null;
        }

        private bool IsTreatingDoctor(ConsultationRecord record)
        {
            Doctor? doctor = CurrentDoctor;
            return doctor != null && record.Appointment != null && record.Appointment.DoctorId == doctor.DoctorId;
        }

        private bool CanView(ConsultationRecord record)
        {
            if (User.IsInRole(Roles.Staff)) return true;
            if (record.Appointment == null) return false;

            if (User.IsInRole(Roles.Doctor))
            {
                return IsTreatingDoctor(record);
            }

            if (User.IsInRole(Roles.Patient))
            {
                Patient? patient = CurrentPatient;
                return patient != null && patient.PatientId == record.Appointment.PatientId;
            }

            return false;
        }
    }
}
