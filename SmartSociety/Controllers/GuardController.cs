using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;

namespace SmartSociety.Controllers
{
    [Authorize(Roles = "Guard")]
    public class GuardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public GuardController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var totalVisitors = await _context.Visitors.CountAsync();

            var activeVisitors = await _context.GateLogs
                .CountAsync(g => g.Status == "Entered" && !g.ExitTime.HasValue);

            var todayEntries = await _context.GateLogs
                .CountAsync(g => g.EntryTime.Date == DateTime.Today);

            ViewBag.TotalVisitors = totalVisitors;
            ViewBag.ActiveVisitors = activeVisitors;
            ViewBag.TodayEntries = todayEntries;

            return View();
        }

        // Verify Visitor Start

        [HttpGet]
        public IActionResult VerifyVisitor()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyVisitor(string gatePassCode)
        {
            if (string.IsNullOrWhiteSpace(gatePassCode))
            {
                ViewBag.Error = "Please enter a gate pass code.";
                return View();
            }

            var visitor = await _context.Visitors
                .Include(v => v.Flat)
                .FirstOrDefaultAsync(v => v.GatePassCode == gatePassCode);

            if (visitor == null)
            {
                ViewBag.Error = "Invalid gate pass code.";
                return View();
            }

            if (visitor.IsUsed)
            {
                ViewBag.Error = "This gate pass has already been used.";
                return View();
            }

            if (DateTime.Now < visitor.ValidFrom)
            {
                ViewBag.Error = "This gate pass is not active yet.";
                return View();
            }

            if (DateTime.Now > visitor.ValidUntil)
            {
                ViewBag.Error = "This gate pass has expired.";
                return View();
            }

            return View("VisitorDetails", visitor);
        }

        // Verify Visitor End

        // Allow Entry Start

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AllowEntry(int visitorId)
        {
            var visitor = await _context.Visitors
                .FirstOrDefaultAsync(v => v.VisitorId == visitorId);

            if (visitor == null)
            {
                return NotFound();
            }

            if (visitor.IsUsed)
            {
                TempData["Error"] = "This gate pass has already been used.";
                return RedirectToAction("VerifyVisitor");
            }

            if (DateTime.Now < visitor.ValidFrom)
            {
                TempData["Error"] = "This gate pass is not active yet.";
                return RedirectToAction("VerifyVisitor");
            }

            if (DateTime.Now > visitor.ValidUntil)
            {
                TempData["Error"] = "This gate pass has expired.";
                return RedirectToAction("VerifyVisitor");
            }

            var gateLog = new GateLog
            {
                VisitorId = visitor.VisitorId,
                GuardId = _userManager.GetUserId(User)!,
                EntryTime = DateTime.Now,
                Status = "Entered"
            };

            _context.GateLogs.Add(gateLog);

            visitor.IsUsed = true;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"Entry allowed for {visitor.VisitorName}.";

            return RedirectToAction("Index");
        }

        // Allow Entry End

        // Gate Logs Start

        public async Task<IActionResult> GateLogs()
        {
            var gateLogs = await _context.GateLogs
                .Include(g => g.Visitor)
                .Include(g => g.Guard)
                .OrderByDescending(g => g.EntryTime)
                .ToListAsync();

            return View(gateLogs);
        }

        // Gate Logs End

        // Mark Exit Start

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkExit(int gateLogId)
        {
            var gateLog = await _context.GateLogs
                .FirstOrDefaultAsync(g => g.GateLogId == gateLogId);

            if (gateLog == null)
            {
                return NotFound();
            }

            if (gateLog.ExitTime.HasValue)
            {
                TempData["Error"] = "This visitor has already exited.";
                return RedirectToAction("GateLogs");
            }

            gateLog.ExitTime = DateTime.Now;
            gateLog.Status = "Exited";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Visitor exit recorded successfully.";

            return RedirectToAction("GateLogs");
        }

        // Mark Exit End
    }
}