using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
using Microsoft.AspNetCore.Identity;
using System.Linq;


namespace SmartSociety.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Flats()
        {
            var flats = await _context.Flats
                .OrderBy(f => f.BlockName)
                .ThenBy(f => f.FlatNumber)
                .ToListAsync();

            return View(flats);
        }

        // Create Flat Start
        [HttpGet]
        public IActionResult CreateFlat()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFlat(
            string blockName,
            string flatNumber,
            string occupancyType)
        {
            if (string.IsNullOrWhiteSpace(blockName) ||
                string.IsNullOrWhiteSpace(flatNumber) ||
                string.IsNullOrWhiteSpace(occupancyType))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            var flat = new Flat
            {
                BlockName = blockName,
                FlatNumber = flatNumber,
                OccupancyType = occupancyType
            };

            _context.Flats.Add(flat);

            await _context.SaveChangesAsync();

            return RedirectToAction("Flats");
        }
        // Create Flat End

        // Edit Flat Start
        [HttpGet]
        public async Task<IActionResult> EditFlat(int id)
        {
            var flat = await _context.Flats.FindAsync(id);

            if (flat == null)
            {
                return NotFound();
            }

            return View(flat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFlat(
            int flatId,
            string blockName,
            string flatNumber,
            string occupancyType)
        {
            var flat = await _context.Flats.FindAsync(flatId);

            if (flat == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(blockName) ||
                string.IsNullOrWhiteSpace(flatNumber) ||
                string.IsNullOrWhiteSpace(occupancyType))
            {
                ViewBag.Error = "All fields are required.";

                return View(flat);
            }

            flat.BlockName = blockName;
            flat.FlatNumber = flatNumber;
            flat.OccupancyType = occupancyType;

            await _context.SaveChangesAsync();

            return RedirectToAction("Flats");
        }
        // Edit Flat End

        // Delete Flat Start
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFlat(int id)
        {
            var flat = await _context.Flats
                .Include(f => f.Residents)
                .Include(f => f.MaintenanceBills)
                .Include(f => f.Visitors)
                .FirstOrDefaultAsync(f => f.FlatId == id);

            if (flat == null)
            {
                return NotFound();
            }

            if (flat.Residents.Any() ||
                flat.MaintenanceBills.Any() ||
                flat.Visitors.Any())
            {
                TempData["Error"] =
                    "This flat cannot be deleted because it has residents, bills, or visitors associated with it.";

                return RedirectToAction("Flats");
            }

            _context.Flats.Remove(flat);

            await _context.SaveChangesAsync();

            return RedirectToAction("Flats");
        }
        // Delete Flat End

        // Resident Management Start
        public async Task<IActionResult> Residents()
        {
            var residents = await _context.Residents
                .Include(r => r.User)
                .Include(r => r.Flat)
                .OrderBy(r => r.User!.UserName)
                .ToListAsync();

            return View(residents);
        }
        // Resident Management End

        // Assign Flat Start
        [HttpGet]
        public async Task<IActionResult> AssignFlat(int id)
        {
            var resident = await _context.Residents
                .Include(r => r.User)
                .Include(r => r.Flat)
                .FirstOrDefaultAsync(r => r.ResidentId == id);

            if (resident == null)
            {
                return NotFound();
            }

            var flats = await _context.Flats
                .OrderBy(f => f.BlockName)
                .ThenBy(f => f.FlatNumber)
                .ToListAsync();

            ViewBag.Flats = flats;

            return View(resident);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignFlat(int residentId, int flatId)
        {
            var resident = await _context.Residents
                .Include(r => r.Flat)
                .FirstOrDefaultAsync(r => r.ResidentId == residentId);

            if (resident == null)
            {
                return NotFound();
            }

            var newFlat = await _context.Flats
                .FirstOrDefaultAsync(f => f.FlatId == flatId);

            if (newFlat == null)
            {
                return NotFound();
            }

            // Remove resident from their previous flat
            if (resident.Flat != null && resident.Flat.FlatId != newFlat.FlatId)
            {
                var previousFlat = resident.Flat;

                var otherResidents = await _context.Residents
                    .Where(r =>
                        r.FlatId == previousFlat.FlatId &&
                        r.ResidentId != resident.ResidentId)
                    .ToListAsync();

                if (!otherResidents.Any())
                {
                    previousFlat.OccupancyType = "Vacant";
                }
            }

            // Assign resident to new flat
            resident.FlatId = newFlat.FlatId;

            // Automatically determine occupancy
            if (resident.ResidentType.Equals(
                "Owner",
                StringComparison.OrdinalIgnoreCase))
            {
                newFlat.OccupancyType = "Owner";
            }
            else if (resident.ResidentType.Equals(
                "Tenant",
                StringComparison.OrdinalIgnoreCase))
            {
                newFlat.OccupancyType = "Rented";
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Residents");
        }
        // Assign Flat End

        // Visitor Management Start

        public async Task<IActionResult> Visitors()
        {
            var visitors = await _context.Visitors
                .Include(v => v.Flat)
                .OrderByDescending(v => v.ValidFrom)
                .ToListAsync();

            return View(visitors);
        }

        // Visitor Management End

        // Gate Logs Start

        public async Task<IActionResult> GateLogs()
        {
            var gateLogs = await _context.GateLogs
                .Include(g => g.Visitor)
                    .ThenInclude(v => v.Flat)
                .Include(g => g.Guard)
                .OrderByDescending(g => g.EntryTime)
                .ToListAsync();

            return View(gateLogs);
        }

        // Gate Logs End

        // Maintenance Bills Start
        public async Task<IActionResult> MaintenanceBills()
        {
            var bills = await _context.MaintenanceBills
                .Include(b => b.Flat)
                .OrderByDescending(b => b.DueDate)
                .ToListAsync();

            return View(bills);
        }

        // Edit Maintenance Bill Start
        [HttpGet]
        public async Task<IActionResult> EditMaintenanceBill(int id)
        {
            var bill = await _context.MaintenanceBills
                .Include(b => b.Flat)
                .FirstOrDefaultAsync(b => b.BillId == id);

            if (bill == null)
            {
                return NotFound();
            }

            return View(bill);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMaintenanceBill(
    int billId,
    DateTime dueDate,
    decimal waterCharges,
    decimal securityCharges,
    decimal repairCharges,
    string paymentStatus)
        {
            var bill = await _context.MaintenanceBills
                .FirstOrDefaultAsync(b => b.BillId == billId);

            if (bill == null)
            {
                return NotFound();
            }

            // Prevent negative charges
            if (waterCharges < 0 ||
                securityCharges < 0 ||
                repairCharges < 0)
            {
                ViewBag.Error = "Charges cannot be negative.";

                bill.DueDate = dueDate;
                bill.WaterCharges = waterCharges;
                bill.SecurityCharges = securityCharges;
                bill.RepairCharges = repairCharges;
                bill.PaymentStatus = paymentStatus;

                return View(bill);
            }

            // Calculate remaining amount automatically
            decimal amountDue =
                waterCharges +
                securityCharges +
                repairCharges;

            bill.DueDate = dueDate;
            bill.WaterCharges = waterCharges;
            bill.SecurityCharges = securityCharges;
            bill.RepairCharges = repairCharges;
            bill.AmountDue = amountDue;
            bill.PaymentStatus = paymentStatus;

            await _context.SaveChangesAsync();

            return RedirectToAction("MaintenanceBills");
        }
        // Edit Maintenance Bill End

        // Create Maintenance Bill Start
        [HttpGet]
        public async Task<IActionResult> CreateMaintenanceBill()
        {
            var flats = await _context.Flats
                .OrderBy(f => f.BlockName)
                .ThenBy(f => f.FlatNumber)
                .ToListAsync();

            ViewBag.Flats = flats;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMaintenanceBill(
    int flatId,
    DateTime dueDate,
    decimal waterCharges,
    decimal securityCharges,
    decimal repairCharges)
        {
            var flat = await _context.Flats
                .FirstOrDefaultAsync(f => f.FlatId == flatId);

            if (flat == null)
            {
                ViewBag.Error = "Selected flat does not exist.";

                ViewBag.Flats = await _context.Flats
                    .OrderBy(f => f.BlockName)
                    .ThenBy(f => f.FlatNumber)
                    .ToListAsync();

                return View();
            }

            decimal amountDue =
                waterCharges +
                securityCharges +
                repairCharges;

            var bill = new MaintenanceBill
            {
                FlatId = flatId,
                AmountDue = amountDue,
                DueDate = dueDate,
                PaymentStatus = "Pending",
                WaterCharges = waterCharges,
                SecurityCharges = securityCharges,
                RepairCharges = repairCharges
            };

            _context.MaintenanceBills.Add(bill);

            await _context.SaveChangesAsync();

            return RedirectToAction("MaintenanceBills");
        }
        // Create Maintenance Bill End

        // Maintenance Bills End

        // Guard Management Start

        [HttpGet]
        public IActionResult CreateGuard()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGuard(
            string fullName,
            string email,
            string phoneNumber,
            string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phoneNumber) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                ViewBag.Error = "An account with this email already exists.";
                return View();
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                PhoneNumber = phoneNumber,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Guard");

                return RedirectToAction("Index");
            }

            ViewBag.Error = string.Join(
                " ",
                result.Errors.Select(e => e.Description));

            return View();
        }

        // Guard Management End

        // Create Maintenance Staff Start

        [HttpGet]
        public IActionResult CreateMaintenanceStaff()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMaintenanceStaff(
            string fullName,
            string email,
            string phoneNumber,
            string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phoneNumber) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                ViewBag.Error = "An account with this email already exists.";
                return View();
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                PhoneNumber = phoneNumber,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(
                    user,
                    "MaintenanceStaff");

                return RedirectToAction("Index");
            }

            ViewBag.Error = string.Join(
                " ",
                result.Errors.Select(e => e.Description));

            return View();
        }

        // Create Maintenance Staff End

        // Complaints Management Start

        public async Task<IActionResult> Complaints()
        {
            var complaints = await _context.Complaints
                .Include(c => c.Resident)
                .ThenInclude(r => r!.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(complaints);
        }

        [HttpGet]
        public async Task<IActionResult> AssignComplaint(int id)
        {
            var complaint = await _context.Complaints
                .Include(c => c.Resident)
                .ThenInclude(r => r!.User)
                .FirstOrDefaultAsync(c => c.ComplaintId == id);

            if (complaint == null)
            {
                return NotFound();
            }

            var staff = await _userManager.GetUsersInRoleAsync("MaintenanceStaff");

            ViewBag.Staff = staff;

            return View(complaint);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignComplaint(
            int complaintId,
            string assignedStaffId)
        {
            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c => c.ComplaintId == complaintId);

            if (complaint == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(assignedStaffId))
            {
                TempData["Error"] = "Please select a maintenance staff member.";

                return RedirectToAction("Complaints");
            }

            var staff = await _userManager.FindByIdAsync(assignedStaffId);

            if (staff == null ||
                !await _userManager.IsInRoleAsync(staff, "MaintenanceStaff"))
            {
                TempData["Error"] = "Invalid maintenance staff member.";

                return RedirectToAction("Complaints");
            }

            complaint.AssignedStaffId = assignedStaffId;

            if (complaint.Status == "Pending")
            {
                complaint.Status = "In Progress";
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Complaints");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateComplaintStatus(
        int complaintId,
        string status)
        {
            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c => c.ComplaintId == complaintId);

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

        // Complaints Management End

        // Staff Management Start
        public async Task<IActionResult> Staff()
        {
            var guards = await _userManager.GetUsersInRoleAsync("Guard");
            var maintenanceStaff =
                await _userManager.GetUsersInRoleAsync("MaintenanceStaff");

            ViewBag.Guards = guards;
            ViewBag.MaintenanceStaff = maintenanceStaff;

            return View();
        }
        // Staff Management End

        // Notices Start

        [HttpGet]
        public IActionResult CreateNotice()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNotice(
            string title,
            string description,
            bool isPublished)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description))
            {
                ViewBag.Error = "Title and description are required.";
                return View();
            }

            var notice = new Notice
            {
                Title = title,
                Description = description,
                CreatedAt = DateTime.Now,
                IsPublished = isPublished
            };

            _context.Notices.Add(notice);

            await _context.SaveChangesAsync();

            return RedirectToAction("Notices");
        }

        public async Task<IActionResult> Notices()
        {
            var notices = await _context.Notices
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notices);
        }

        // Notices End

        // Edit Notice Start

        [HttpGet]
        public async Task<IActionResult> EditNotice(int id)
        {
            var notice = await _context.Notices
                .FirstOrDefaultAsync(n => n.NoticeId == id);

            if (notice == null)
            {
                return NotFound();
            }

            return View(notice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNotice(
            int noticeId,
            string title,
            string description,
            bool isPublished)
        {
            var notice = await _context.Notices
                .FirstOrDefaultAsync(n => n.NoticeId == noticeId);

            if (notice == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description))
            {
                ViewBag.Error = "Title and description are required.";
                return View(notice);
            }

            notice.Title = title;
            notice.Description = description;
            notice.IsPublished = isPublished;

            await _context.SaveChangesAsync();

            return RedirectToAction("Notices");
        }

        // Edit Notice End

        // Delete Notice Start

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteNotice(int id)
        {
            var notice = await _context.Notices
                .FirstOrDefaultAsync(n => n.NoticeId == id);

            if (notice == null)
            {
                return NotFound();
            }

            _context.Notices.Remove(notice);

            await _context.SaveChangesAsync();

            return RedirectToAction("Notices");
        }

        // Delete Notice End

        // Amenities Start
        public async Task<IActionResult> Amenities()
        {
            var amenities = await _context.Amenities
                .OrderBy(a => a.Name)
                .ToListAsync();

            return View(amenities);
        }

        // Create
        [HttpGet]
        public IActionResult CreateAmenity()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAmenity(
            string name,
            string description)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(description))
            {
                ViewBag.Error = "Name and description are required.";
                return View();
            }

            var amenity = new Amenity
            {
                Name = name,
                Description = description
            };

            _context.Amenities.Add(amenity);

            await _context.SaveChangesAsync();

            return RedirectToAction("Amenities");
        }

        // Amenity Bookings
        public async Task<IActionResult> AmenityBookings()
        {
            var bookings = await _context.AmenityBookings
                .Include(b => b.Amenity)
                .Include(b => b.Resident)
                    .ThenInclude(r => r.User)
                .OrderByDescending(b => b.BookingDate)
                .ThenBy(b => b.StartTime)
                .ToListAsync();

            return View(bookings);
        }

        // Cancel Booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelAmenityBooking(int id)
        {
            var booking = await _context.AmenityBookings
                .FirstOrDefaultAsync(b => b.AmenityBookingId == id);

            if (booking == null)
            {
                return NotFound();
            }

            booking.Status = "Cancelled";

            await _context.SaveChangesAsync();

            return RedirectToAction("AmenityBookings");
        }
        // Amenities End

        // Polls Start
        public async Task<IActionResult> Polls()
        {
            var polls = await _context.Polls
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(polls);
        }

        [HttpGet]
        public IActionResult CreatePoll()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePoll(
            string question,
            string options)
        {
            if (string.IsNullOrWhiteSpace(question) ||
                string.IsNullOrWhiteSpace(options))
            {
                ViewBag.Error = "Question and options are required.";
                return View();
            }

            var pollOptions = options
                .Split(',')
                .Select(o => o.Trim())
                .Where(o => !string.IsNullOrWhiteSpace(o))
                .Distinct()
                .ToList();

            if (pollOptions.Count < 2)
            {
                ViewBag.Error = "A poll must have at least two options.";
                return View();
            }

            var poll = new Poll
            {
                Question = question,
                Options = string.Join(",", pollOptions),
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Polls.Add(poll);

            await _context.SaveChangesAsync();

            return RedirectToAction("Polls");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePoll(int id)
        {
            var poll = await _context.Polls
                .FirstOrDefaultAsync(p => p.PollId == id);

            if (poll == null)
            {
                return NotFound();
            }

            poll.IsActive = !poll.IsActive;

            await _context.SaveChangesAsync();

            return RedirectToAction("Polls");
        }
        // Results
        public async Task<IActionResult> PollResults(int id)
        {
            var poll = await _context.Polls
                .FirstOrDefaultAsync(p => p.PollId == id);

            if (poll == null)
            {
                return NotFound();
            }

            var votes = await _context.PollVotes
                .Include(v => v.Resident)
                    .ThenInclude(r => r.User)
                .Where(v => v.PollId == id)
                .ToListAsync();

            ViewBag.Votes = votes;

            return View(poll);
        }
        // Polls End

        // Emergency Contacts Start
        public async Task<IActionResult> EmergencyContacts()
        {
            var contacts = await _context.EmergencyContacts
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(contacts);
        }
        // Create
        [HttpGet]
        public IActionResult CreateEmergencyContact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmergencyContact(
            string name,
            string phoneNumber,
            string? description)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(phoneNumber))
            {
                ViewBag.Error = "Name and phone number are required.";
                return View();
            }

            var contact = new EmergencyContact
            {
                Name = name,
                PhoneNumber = phoneNumber,
                Description = description,
                IsActive = true
            };

            _context.EmergencyContacts.Add(contact);

            await _context.SaveChangesAsync();

            return RedirectToAction("EmergencyContacts");
        }

        // Edit
        [HttpGet]
        public async Task<IActionResult> EditEmergencyContact(int id)
        {
            var contact = await _context.EmergencyContacts
                .FindAsync(id);

            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmergencyContact(
            int id,
            string name,
            string phoneNumber,
            string? description)
        {
            var contact = await _context.EmergencyContacts
                .FindAsync(id);

            if (contact == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(phoneNumber))
            {
                ViewBag.Error = "Name and phone number are required.";
                return View(contact);
            }

            contact.Name = name;
            contact.PhoneNumber = phoneNumber;
            contact.Description = description;

            await _context.SaveChangesAsync();

            return RedirectToAction("EmergencyContacts");
        }
        // Toggle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleEmergencyContact(int id)
        {
            var contact = await _context.EmergencyContacts
                .FindAsync(id);

            if (contact == null)
            {
                return NotFound();
            }

            contact.IsActive = !contact.IsActive;

            await _context.SaveChangesAsync();

            return RedirectToAction("EmergencyContacts");
        }
        // Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEmergencyContact(int id)
        {
            var contact = await _context.EmergencyContacts
                .FindAsync(id);

            if (contact == null)
            {
                return NotFound();
            }

            _context.EmergencyContacts.Remove(contact);

            await _context.SaveChangesAsync();

            return RedirectToAction("EmergencyContacts");
        }
        // Alerts
        public async Task<IActionResult> EmergencyAlerts()
        {
            var alerts = await _context.EmergencyAlerts
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(alerts);
        }

        [HttpGet]
        public IActionResult CreateEmergencyAlert()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmergencyAlert(
            string title,
            string message)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(message))
            {
                ViewBag.Error = "Title and message are required.";
                return View();
            }

            var alert = new EmergencyAlert
            {
                Title = title,
                Message = message,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.EmergencyAlerts.Add(alert);

            await _context.SaveChangesAsync();

            return RedirectToAction("EmergencyAlerts");
        }
        // Emergency Contacts End

        // Vehicles Start
        public async Task<IActionResult> Vehicles()
        {
            var vehicles = await _context.Vehicles
                .Include(v => v.Resident)
                    .ThenInclude(r => r.User)
                .Include(v => v.Resident)
                    .ThenInclude(r => r.Flat)
                .OrderBy(v => v.RegistrationNumber)
                .ToListAsync();

            return View(vehicles);
        }


        // Vehicles End


    }
}