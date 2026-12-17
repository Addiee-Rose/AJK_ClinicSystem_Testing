using AJK_ClinicSystem.Data;
using AJK_ClinicSystem.Models;
using AJK_ClinicSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AJK_ClinicSystem.Controllers
{
    [Authorize]
    public class DoctorsController : ClinicControllerBase
    {
        private readonly IPasswordHasher<UserAccount> _hasher;

        public DoctorsController(ClinicDbContext context, IPasswordHasher<UserAccount> hasher) : base(context)
        {
            _hasher = hasher;
        }

        [Authorize(Roles = Roles.Staff)]
        public IActionResult Index(string? search)
        {
            IQueryable<Doctor> doctors = _context.Doctors.Include(d => d.Specialization);

            if (!string.IsNullOrWhiteSpace(search))
            {
                doctors = doctors.Where(d => d.FullName.Contains(search) ||
                                             d.Specialization!.SpecializationName.Contains(search) ||
                                             d.AvailableDays.Contains(search));
            }

            ViewData["Search"] = search;
            return View(doctors.OrderBy(d => d.FullName).ToList());
        }

        [Authorize(Roles = Roles.Staff)]
        public IActionResult Details(int id)
        {
            Doctor? doctor = _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Specialization)
                .FirstOrDefault(d => d.DoctorId == id);
            if (doctor == null) return NotFound();

            return View(doctor);
        }

        [Authorize(Roles = Roles.Doctor)]
        public IActionResult MySchedule()
        {
            Doctor? current = CurrentDoctor;
            if (current == null) return NotFound();

            Doctor? doctor = _context.Doctors
                .Include(d => d.Specialization)
                .Include("Appointments.Patient")
                .Include("Appointments.Status")
                .FirstOrDefault(d => d.DoctorId == current.DoctorId);

            return View(doctor);
        }

        [HttpGet]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Create()
        {
            PopulateSpecializations();
            return View(new DoctorCreateViewModel
            {
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Create(DoctorCreateViewModel vm)
        {
            CheckSchedule(vm.AvailableDays, vm.StartTime, vm.EndTime);

            if (_context.Users.Any(u => u.Email == vm.Email))
            {
                ModelState.AddModelError("Email", "This email is already used by another account.");
            }

            if (!ModelState.IsValid)
            {
                PopulateSpecializations();
                return View(vm);
            }

            var account = new UserAccount { Email = vm.Email, RoleId = Roles.DoctorId };
            account.PasswordHash = _hasher.HashPassword(account, vm.Password);

            var doctor = new Doctor
            {
                User = account,
                FullName = vm.FullName,
                SpecializationId = vm.SpecializationId,
                AvailableDays = vm.AvailableDays,
                StartTime = vm.StartTime,
                EndTime = vm.EndTime
            };

            _context.Doctors.Add(doctor);
            _context.SaveChanges();

            TempData["Success"] = "Doctor added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Edit(int id)
        {
            Doctor? doctor = _context.Doctors.Find(id);
            if (doctor == null) return NotFound();

            PopulateSpecializations();
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Edit(int id, Doctor doctor)
        {
            if (id != doctor.DoctorId) return NotFound();

            CheckSchedule(doctor.AvailableDays, doctor.StartTime, doctor.EndTime);

            if (!ModelState.IsValid)
            {
                PopulateSpecializations();
                return View(doctor);
            }

            Doctor? existing = _context.Doctors.Find(id);
            if (existing == null) return NotFound();

            existing.FullName = doctor.FullName;
            existing.SpecializationId = doctor.SpecializationId;
            existing.AvailableDays = doctor.AvailableDays;
            existing.StartTime = doctor.StartTime;
            existing.EndTime = doctor.EndTime;

            _context.SaveChanges();

            TempData["Success"] = "Doctor updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult Delete(int id)
        {
            Doctor? doctor = _context.Doctors
                .Include(d => d.Specialization)
                .FirstOrDefault(d => d.DoctorId == id);
            if (doctor == null) return NotFound();

            return View(doctor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Roles.Staff)]
        public IActionResult DeleteConfirmed(int id)
        {
            Doctor? doctor = _context.Doctors.Find(id);
            if (doctor == null) return NotFound();

            bool hasActiveAppointments = _context.Appointments
                .Any(a => a.DoctorId == id && a.StatusId != AppointmentStatus.CancelledId);

            if (hasActiveAppointments)
            {
                TempData["Error"] = "This doctor still has appointments. Cancel them first before deleting the doctor.";
                return RedirectToAction(nameof(Index));
            }

            List<Appointment> oldAppointments = _context.Appointments.Where(a => a.DoctorId == id).ToList();
            _context.Appointments.RemoveRange(oldAppointments);

            UserAccount? account = _context.Users.Find(doctor.UserId);
            _context.Doctors.Remove(doctor);
            if (account != null) _context.Users.Remove(account);

            _context.SaveChanges();

            TempData["Success"] = "Doctor deleted.";
            return RedirectToAction(nameof(Index));
        }

        private void PopulateSpecializations()
        {
            ViewBag.Specializations = new SelectList(_context.Specializations.OrderBy(s => s.SpecializationName), "SpecializationId", "SpecializationName");
        }

        private void CheckSchedule(string availableDays, TimeSpan startTime, TimeSpan endTime)
        {
            if (Doctor.ParseDays(availableDays) == null)
            {
                ModelState.AddModelError("AvailableDays", "Use day names like: Mon, Tue, Wed.");
            }

            if (startTime >= endTime)
            {
                ModelState.AddModelError("EndTime", "End time must be later than start time.");
            }
        }
    }
}