using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AJK_ClinicSystem.Data;
using AJK_ClinicSystem.Models;
using AJK_ClinicSystem.Services;
using AJK_ClinicSystem.ViewModels;

namespace AJK_ClinicSystem.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : Controller
    {
        private readonly ClinicDbContext _context;
        private readonly IPasswordHasher<UserAccount> _hasher;
        private readonly AiService _ai;

        public AdminController(ClinicDbContext context, IPasswordHasher<UserAccount> hasher, AiService ai)
        {
            _context = context;
            _hasher = hasher;
            _ai = ai;
        }

        public async Task<IActionResult> Dashboard(bool summary = false)
        {
            var vm = new AdminDashboardViewModel
            {
                TotalPatients = _context.Patients.Count(),
                TotalDoctors = _context.Doctors.Count(),
                TotalStaff = _context.StaffMembers.Count(),
                PendingAppointments = _context.Appointments.Count(a => a.StatusId == AppointmentStatus.PendingId),
                ApprovedAppointments = _context.Appointments.Count(a => a.StatusId == AppointmentStatus.ApprovedId),
                CompletedAppointments = _context.Appointments.Count(a => a.StatusId == AppointmentStatus.CompletedId),
                CancelledAppointments = _context.Appointments.Count(a => a.StatusId == AppointmentStatus.CancelledId)
            };

            vm.AppointmentsPerDoctor = _context.Doctors
                .OrderBy(d => d.FullName)
                .Select(d => new DoctorAppointmentCount
                {
                    DoctorName = d.FullName,
                    Total = _context.Appointments.Count(a => a.DoctorId == d.DoctorId)
                })
                .ToList();

            if (summary)
            {
                string facts =
                    "Patients: " + vm.TotalPatients + ". Doctors: " + vm.TotalDoctors + ". Staff: " + vm.TotalStaff + ". " +
                    "Appointments - Pending: " + vm.PendingAppointments + ", Approved: " + vm.ApprovedAppointments +
                    ", Completed: " + vm.CompletedAppointments + ", Cancelled: " + vm.CancelledAppointments + ". " +
                    "Appointments per doctor: " +
                    string.Join("; ", vm.AppointmentsPerDoctor.Select(d => d.DoctorName + " " + d.Total));

                string instruction =
                    "You write a short summary (3 to 4 plain sentences) of clinic statistics for the clinic administrator. " +
                    "Use ONLY the numbers given. Do not invent numbers or give medical advice.";

                vm.AiSummary = await _ai.AskAsync(instruction, facts) ?? "The AI summary is not available right now.";
            }

            return View(vm);
        }

        public IActionResult Staff(string? search)
        {
            IQueryable<ClinicStaff> staff = _context.StaffMembers
                .Include(s => s.User)
                .Include(s => s.Position);

            if (!string.IsNullOrWhiteSpace(search))
            {
                staff = staff.Where(s => s.FullName.Contains(search) ||
                                         s.Position!.PositionName.Contains(search) ||
                                         s.User!.Email.Contains(search));
            }

            ViewData["Search"] = search;
            return View(staff.OrderBy(s => s.FullName).ToList());
        }

        public IActionResult Accounts(string? search)
        {
            IQueryable<UserAccount> accounts = _context.Users.Include(u => u.Role);

            if (!string.IsNullOrWhiteSpace(search))
            {
                accounts = accounts.Where(u => u.Email.Contains(search) || u.Role!.RoleName.Contains(search));
            }

            ViewData["Search"] = search;
            return View(accounts.OrderBy(u => u.Role!.RoleName).ThenBy(u => u.Email).ToList());
        }

        [HttpGet]
        public IActionResult CreateStaff()
        {
            PopulatePositions();
            return View(new StaffCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateStaff(StaffCreateViewModel vm)
        {
            if (_context.Users.Any(u => u.Email == vm.Email))
            {
                ModelState.AddModelError("Email", "This email is already used by another account.");
            }

            if (!ModelState.IsValid)
            {
                PopulatePositions();
                return View(vm);
            }

            var account = new UserAccount { Email = vm.Email, RoleId = Roles.StaffId };
            account.PasswordHash = _hasher.HashPassword(account, vm.Password);

            var staff = new ClinicStaff
            {
                User = account,
                FullName = vm.FullName,
                PositionId = vm.PositionId
            };

            _context.StaffMembers.Add(staff);
            _context.SaveChanges();

            TempData["Success"] = "Staff member added successfully.";
            return RedirectToAction(nameof(Staff));
        }

        [HttpGet]
        public IActionResult EditStaff(int id)
        {
            ClinicStaff? staff = _context.StaffMembers.Find(id);
            if (staff == null) return NotFound();

            PopulatePositions();
            return View(staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditStaff(int id, ClinicStaff staff)
        {
            if (id != staff.StaffId) return NotFound();

            if (!ModelState.IsValid)
            {
                PopulatePositions();
                return View(staff);
            }

            ClinicStaff? existing = _context.StaffMembers.Find(id);
            if (existing == null) return NotFound();

            existing.FullName = staff.FullName;
            existing.PositionId = staff.PositionId;
            _context.SaveChanges();

            TempData["Success"] = "Staff member updated successfully.";
            return RedirectToAction(nameof(Staff));
        }

        [HttpGet]
        public IActionResult DeleteStaff(int id)
        {
            ClinicStaff? staff = _context.StaffMembers
                .Include(s => s.Position)
                .FirstOrDefault(s => s.StaffId == id);
            if (staff == null) return NotFound();

            return View(staff);
        }

        [HttpPost, ActionName("DeleteStaff")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteStaffConfirmed(int id)
        {
            ClinicStaff? staff = _context.StaffMembers.Find(id);
            if (staff == null) return NotFound();

            UserAccount? account = _context.Users.Find(staff.UserId);

            _context.StaffMembers.Remove(staff);
            if (account != null) _context.Users.Remove(account);
            _context.SaveChanges();

            TempData["Success"] = "Staff member deleted.";
            return RedirectToAction(nameof(Staff));
        }

        [HttpGet]
        public IActionResult ResetPassword(int id)
        {
            UserAccount? account = _context.Users.Find(id);
            if (account == null) return NotFound();

            return View(new ResetPasswordViewModel { UserId = account.UserId, Email = account.Email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(ResetPasswordViewModel vm)
        {
            UserAccount? account = _context.Users.Find(vm.UserId);
            if (account == null) return NotFound();

            if (!ModelState.IsValid)
            {
                vm.Email = account.Email;
                return View(vm);
            }

            account.PasswordHash = _hasher.HashPassword(account, vm.NewPassword);
            _context.SaveChanges();

            TempData["Success"] = "Password reset for " + account.Email + ".";
            return RedirectToAction(nameof(Accounts));
        }

        private void PopulatePositions()
        {
            ViewBag.Positions = new SelectList(_context.StaffPositions.OrderBy(p => p.PositionName), "PositionId", "PositionName");
        }
    }
}
