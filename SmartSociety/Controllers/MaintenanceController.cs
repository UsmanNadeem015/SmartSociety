using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;

namespace SmartSociety.Controllers
{
    [Authorize(Roles = "MaintenanceStaff")]
    public class MaintenanceController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public MaintenanceController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Assigned Complaints Start

        public async Task<IActionResult> Complaints()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var complaints = await _context.Complaints
                .Include(c => c.Resident)
                .ThenInclude(r => r!.User)
                .Include(c => c.Resident)
                .ThenInclude(r => r!.Flat)
                .Where(c => c.AssignedStaffId == user.Id)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return View(complaints);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateComplaintStatus(
    int complaintId,
    string status)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c =>
                    c.ComplaintId == complaintId &&
                    c.AssignedStaffId == user.Id);

            if (complaint == null)
            {
                return NotFound();
            }

            if (status != "Pending" &&
                status != "In Progress" &&
                status != "Resolved")
            {
                return BadRequest();
            }

            complaint.Status = status;

            await _context.SaveChangesAsync();

            return RedirectToAction("Complaints");
        }

        // Assigned Complaints End
    }
}