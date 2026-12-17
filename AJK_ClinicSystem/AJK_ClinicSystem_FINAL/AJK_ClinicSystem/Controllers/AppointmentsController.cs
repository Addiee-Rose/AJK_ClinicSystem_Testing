using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AJK_ClinicSystem.Data;
using AJK_ClinicSystem.Models;
using AJK_ClinicSystem.Services;
using AJK_ClinicSystem.ViewModels;

namespace AJK_ClinicSystem.Controllers
{
    [Authorize(Roles = Roles.Staff + "," + Roles.Doctor + "," + Roles.Patient)]
    public class AppointmentsController : ClinicControllerBase
    {
        private readonly AiService _ai;

        public AppointmentsController(ClinicDbContext context, AiService ai) : base(context)
        {
            _ai = ai;
        }

        public IActionResult Index(string? status, string? search, DateTime? date)
        {
            IQueryable<Appointment> query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Status);

            if (User.IsInRole(Roles.Patient))
            {
                int patientId = CurrentPatient?.PatientId ?? 0;
                query = query.Where(a => a.PatientId == patientId);
            }
            else if (User.IsInRole(Roles.Doctor))
            {
                int doctorId = CurrentDoctor?.DoctorId ?? 0;
                query = query.Where(a => a.DoctorId == doctorId);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(a => a.Status!.StatusName == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a => a.Patient!.FullName.Contains(search) ||
                                         a.Doctor!.FullName.Contains(search) ||
                                         a.Reason.Contains(search));
            }

            if (date.HasValue)
            {
                DateTime day = date.Value.Date;
                query = query.Where(a => a.AppointmentDate == day);
            }

            ViewData["StatusFilter"] = status;
            ViewData["Search"] = search;
            ViewData["Date"] = date?.ToString("yyyy-MM-dd");

            List<Appointment> appointments = query
                .OrderByDescending(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToList();

            return View(appointments);
        }

        public IActionResult Details(int id)
        {
            Appointment? appointment = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Status)
                .Include(a => a.ConsultationRecord)
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appointment == null) return NotFound();
            if (!CanView(appointment)) return Forbid();

            return View(appointment);
        }

        [HttpGet]
        [Authorize(Roles = Roles.Patient)]
        public IActionResult Create()
        {
            var vm = new RequestAppointmentViewModel { AppointmentDate = DateTime.Today.AddDays(1) };
            FillDoctorList(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Patient)]
        public IActionResult Create(RequestAppointmentViewModel vm)
        {
            Patient? patient = CurrentPatient;
            if (patient == null) return Forbid();

            Doctor? doctor = _context.Doctors.Find(vm.DoctorId);
            if (doctor == null)
            {
                ModelState.AddModelError("DoctorId", "Please choose a doctor.");
            }
            else
            {
                string? problem = CheckSchedule(doctor, vm.AppointmentDate, vm.AppointmentTime);
                if (problem != null) ModelState.AddModelError(string.Empty, problem);
            }

            if (!ModelState.IsValid)
            {
                FillDoctorList(vm);
                return View(vm);
            }

            var appointment = new Appointment
            {
                PatientId = patient.PatientId,
                DoctorId = vm.DoctorId,
                AppointmentDate = vm.AppointmentDate.Date,
                AppointmentTime = vm.AppointmentTime,
                Reason = vm.Reason,
                StatusId = AppointmentStatus.PendingId
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            TempData["Success"] = "Your appointment request was sent. Please wait for the clinic to approve it.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = Roles.Patient)]
        public async Task<IActionResult> SuggestDoctor(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                return Json(new { found = false, message = "Type your reason for the visit first." });
            }

            if (reason.Length > 300) reason = reason.Substring(0, 300);

            List<string> specializations = _context.Doctors
                .Include(d => d.Specialization)
                .Select(d => d.Specialization!.SpecializationName)
                .Distinct()
                .ToList();

            string instruction =
                "You help patients of a small clinic choose the kind of doctor to see. " +
                "The clinic has these specializations: " + string.Join(", ", specializations) + ". " +
                "Reply with ONLY the one specialization from that list that best fits the patient's reason. " +
                "If none fits, reply with exactly: NONE. Never give a diagnosis or medical advice.";

            string? answer = await _ai.AskAsync(instruction, reason);

            string? match = specializations.FirstOrDefault(s =>
                answer != null && s.Equals(answer.Trim().Trim('.'), StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                return Json(new { found = false, message = "No suggestion available. Please choose a doctor yourself." });
            }

            var doctors = _context.Doctors
                .Include(d => d.Specialization)
                .Where(d => d.Specialization!.SpecializationName == match)
                .OrderBy(d => d.FullName)
                .Select(d => new { id = d.DoctorId, name = d.FullName, days = d.AvailableDays })
                .ToList();

            return Json(new { found = true, specialization = match, doctors });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Approve(int id)
        {
            Appointment? appointment = _context.Appointments.Find(id);
            if (appointment == null) return NotFound();

            if (appointment.StatusId != AppointmentStatus.PendingId)
            {
                TempData["Error"] = "Only pending appointments can be approved.";
                return RedirectToAction(nameof(Index));
            }

            if (HasApprovedConflict(appointment.DoctorId, appointment.AppointmentDate, appointment.AppointmentTime, appointment.AppointmentId))
            {
                TempData["Error"] = "The doctor already has an approved appointment at that date and time. Reschedule this one instead.";
                return RedirectToAction(nameof(Index));
            }

            appointment.StatusId = AppointmentStatus.ApprovedId;
            _context.SaveChanges();

            TempData["Success"] = "Appointment approved.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Reschedule(int id)
        {
            Appointment? appointment = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appointment == null) return NotFound();

            if (appointment.StatusId != AppointmentStatus.PendingId && appointment.StatusId != AppointmentStatus.ApprovedId)
            {
                TempData["Error"] = "Only pending or approved appointments can be rescheduled.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new RescheduleViewModel
            {
                AppointmentId = appointment.AppointmentId,
                PatientName = appointment.Patient?.FullName,
                DoctorName = appointment.Doctor?.FullName,
                AppointmentDate = appointment.AppointmentDate,
                AppointmentTime = appointment.AppointmentTime
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Reschedule(RescheduleViewModel vm)
        {
            Appointment? appointment = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefault(a => a.AppointmentId == vm.AppointmentId);

            if (appointment == null || appointment.Doctor == null) return NotFound();

            if (appointment.StatusId != AppointmentStatus.PendingId && appointment.StatusId != AppointmentStatus.ApprovedId)
            {
                TempData["Error"] = "Only pending or approved appointments can be rescheduled.";
                return RedirectToAction(nameof(Index));
            }

            string? problem = CheckSchedule(appointment.Doctor, vm.AppointmentDate, vm.AppointmentTime);

            if (problem == null && appointment.StatusId == AppointmentStatus.ApprovedId &&
                HasApprovedConflict(appointment.DoctorId, vm.AppointmentDate, vm.AppointmentTime, appointment.AppointmentId))
            {
                problem = "The doctor already has an approved appointment at that date and time.";
	    }

            if (problem != null) ModelState.AddModelError(string.Empty, problem);

            if (!ModelState.IsValid)
            {
                vm.PatientName = appointment.Patient?.FullName;
                vm.DoctorName = appointment.Doctor.FullName;
                return View(vm);
            }

            appointment.AppointmentDate = vm.AppointmentDate.Date;
            appointment.AppointmentTime = vm.AppointmentTime;
            _context.SaveChanges();

            TempData["Success"] = "Appointment rescheduled.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Cancel(int id)
        {
            Appointment? appointment = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Status)
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appointment == null) return NotFound();

            return View(appointment);
        }

        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult CancelConfirmed(int id)
        {
            Appointment? appointment = _context.Appointments.Find(id);
            if (appointment == null) return NotFound();

            if (appointment.StatusId != AppointmentStatus.PendingId && appointment.StatusId != AppointmentStatus.ApprovedId)
            {
                TempData["Error"] = "Only pending or approved appointments can be cancelled.";
                return RedirectToAction(nameof(Index));
            }

            appointment.StatusId = AppointmentStatus.CancelledId;
            _context.SaveChanges();

            TempData["Success"] = "Appointment cancelled.";
            return RedirectToAction(nameof(Index));
        }

        private void FillDoctorList(RequestAppointmentViewModel vm)
        {
            List<Doctor> doctors = _context.Doctors
                .Include(d => d.Specialization)
                .OrderBy(d => d.FullName)
                .ToList();

            vm.Doctors = doctors.Select(d => new SelectListItem
            {
                Value = d.DoctorId.ToString(),
                Text = d.FullName + " - " + d.Specialization?.SpecializationName + " (" + d.AvailableDays + ")"
            }).ToList();
        }

        private static string? CheckSchedule(Doctor doctor, DateTime date, TimeSpan time)
        {
            if (date.Date < DateTime.Today)
            {
                return "The appointment date cannot be in the past.";
            }

            if (date.Date == DateTime.Today && time <= DateTime.Now.TimeOfDay)
            {
                return "That time has already passed today. Please choose a later time or another day.";
            }

            if (!doctor.IsAvailableOn(date))
            {
                return "The doctor is not available on " + date.ToString("dddd") + ". Available days: " + doctor.AvailableDays + ".";
            }

            if (time < doctor.StartTime || time >= doctor.EndTime)
            {
                return "Please choose a time between " + doctor.StartTime.ToString(@"hh\:mm") + " and " + doctor.EndTime.ToString(@"hh\:mm") + ".";
            }

            return null;
        }

        private bool HasApprovedConflict(int doctorId, DateTime date, TimeSpan time, int ignoreAppointmentId)
        {
            DateTime day = date.Date;

            return _context.Appointments.Any(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDate == day &&
                a.AppointmentTime == time &&
                a.StatusId == AppointmentStatus.ApprovedId &&
                a.AppointmentId != ignoreAppointmentId);
        }

        private bool CanView(Appointment appointment)
        {
            if (User.IsInRole(Roles.Staff)) return true;

            if (User.IsInRole(Roles.Patient))
            {
                Patient? patient = CurrentPatient;
                return patient != null && patient.PatientId == appointment.PatientId;
            }

            if (User.IsInRole(Roles.Doctor))
            {
                Doctor? doctor = CurrentDoctor;
                return doctor != null && doctor.DoctorId == appointment.DoctorId;
            }

            return false;
        }
    }
}