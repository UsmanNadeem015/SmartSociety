using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using Microsoft.AspNetCore.Identity;
using SmartSociety.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;


namespace SmartSociety.Controllers
{
    [Authorize(Roles = "Resident")]
    public class ResidentController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        
        public ResidentController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var activeAlerts = await _context.EmergencyAlerts
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            ViewBag.EmergencyAlerts = activeAlerts;

            return View();
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(user);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
            string fullName,
            string phoneNumber)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phoneNumber))
            {
                ViewBag.Error = "Full name and phone number are required.";
                return View(user);
            }

            user.FullName = fullName;
            user.PhoneNumber = phoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return RedirectToAction("Profile");
            }

            ViewBag.Error = string.Join(
                " ",
                result.Errors.Select(e => e.Description));

            return View(user);
        }

        public async Task<IActionResult> MyFlat()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .Include(r => r.Flat)
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return View(null);
            }

            return View(resident);
        }

        public async Task<IActionResult> MaintenanceBills()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return View(new List<MaintenanceBill>());
            }

            var bills = await _context.MaintenanceBills
                .Where(b => b.FlatId == resident.FlatId)
                .OrderByDescending(b => b.DueDate)
                .ToListAsync();

            return View(bills);
        }

        public async Task<IActionResult> BillDetails(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MaintenanceBills");
            }

            var bill = await _context.MaintenanceBills
                .FirstOrDefaultAsync(b =>
                    b.BillId == id &&
                    b.FlatId == resident.FlatId);

            if (bill == null)
            {
                return NotFound();
            }

            return View(bill);
        }
        public async Task<IActionResult> Visitors()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return View(new List<Visitor>());
            }

            var visitors = await _context.Visitors
                .Where(v => v.FlatId == resident.FlatId)
                .OrderByDescending(v => v.ValidFrom)
                .ToListAsync();

            return View(visitors);
        }

        [HttpGet]
        public IActionResult RegisterVisitor()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterVisitor(
         string visitorName,
         string phone,
         string vehicleNumber,
         DateTime validFrom,
         DateTime validUntil)
         {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            if (string.IsNullOrWhiteSpace(visitorName) ||
                string.IsNullOrWhiteSpace(phone))
            {
                ViewBag.Error = "Visitor name and phone number are required.";
                return View();
            }

            if (validUntil <= validFrom)
            {
                ViewBag.Error = "Valid until must be later than valid from.";
                return View();
            }

            var gatePassCode =
                Guid.NewGuid().ToString("N")[..8].ToUpper();

            if (resident.FlatId == null)
            {
                ViewBag.Error = "You must be assigned to a flat before registering a visitor.";
                return View();
            }

            var visitor = new Visitor
            {
                FlatId = resident.FlatId.Value,
                VisitorName = visitorName,
                Phone = phone,
                VehicleNumber = vehicleNumber ?? string.Empty,
                GatePassCode = gatePassCode,
                ValidFrom = validFrom,
                ValidUntil = validUntil,
                IsUsed = false
            };

            _context.Visitors.Add(visitor);

            await _context.SaveChangesAsync();

            return RedirectToAction("Visitors");
         }

        // Complaints Start

        public async Task<IActionResult> Complaints()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return View(new List<Complaint>());
            }

            var complaints = await _context.Complaints
                .Where(c => c.ResidentId == resident.ResidentId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(complaints);
        }

        [HttpGet]
        public IActionResult CreateComplaint()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateComplaint(
    string category,
    string description,
    IFormFile? photo)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            if (string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(description))
            {
                ViewBag.Error = "Category and description are required.";
                return View();
            }

            string? photoPath = null;

            if (photo != null && photo.Length > 0)
            {
                var allowedExtensions = new[]
                {
            ".jpg",
            ".jpeg",
            ".png"
        };

                var extension = Path.GetExtension(photo.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ViewBag.Error = "Only JPG, JPEG and PNG images are allowed.";
                    return View();
                }

                if (photo.Length > 5 * 1024 * 1024)
                {
                    ViewBag.Error = "Photo size must be less than 5 MB.";
                    return View();
                }

                var uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "complaints");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName =
                    Guid.NewGuid().ToString() + extension;

                var filePath = Path.Combine(
                    uploadsFolder,
                    uniqueFileName);

                using (var stream = new FileStream(
                    filePath,
                    FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                photoPath =
                    "/uploads/complaints/" + uniqueFileName;
            }

            var complaint = new Complaint
            {
                ResidentId = resident.ResidentId,
                Category = category,
                Description = description,
                Status = "Pending",
                PhotoPath = photoPath,
                CreatedAt = DateTime.Now
            };

            _context.Complaints.Add(complaint);

            await _context.SaveChangesAsync();

            return RedirectToAction("Complaints");
        }

        // Complaints End

        // Residents Start
        public async Task<IActionResult> Notices()
        {
            var notices = await _context.Notices
                .Where(n => n.IsPublished)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notices);
        }
        // Residents Start

        // Amenities Start
        public async Task<IActionResult> Amenities()
        {
            var amenities = await _context.Amenities
                .OrderBy(a => a.Name)
                .ToListAsync();

            return View(amenities);
        }

        // Booking
        [HttpGet]
        public async Task<IActionResult> BookAmenity(int id)
        {
            var amenity = await _context.Amenities
                .FirstOrDefaultAsync(a => a.AmenityId == id);

            if (amenity == null)
            {
                return NotFound();
            }

            return View(amenity);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAmenity(
    int amenityId,
    DateTime bookingDate,
    TimeSpan startTime,
    TimeSpan endTime)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var amenity = await _context.Amenities
                .FirstOrDefaultAsync(a => a.AmenityId == amenityId);

            if (amenity == null)
            {
                return NotFound();
            }

            if (endTime <= startTime)
            {
                ViewBag.Error = "End time must be later than start time.";
                return View(amenity);
            }

            if (bookingDate.Date < DateTime.Today)
            {
                ViewBag.Error = "Booking date cannot be in the past.";
                return View(amenity);
            }

            // Check for overlapping bookings
            var overlappingBooking = await _context.AmenityBookings
                .AnyAsync(b =>
                    b.AmenityId == amenityId &&
                    b.BookingDate.Date == bookingDate.Date &&
                    b.Status == "Confirmed" &&
                    startTime < b.EndTime &&
                    endTime > b.StartTime);

            if (overlappingBooking)
            {
                ViewBag.Error =
                    "This amenity is already booked during the selected time.";

                return View(amenity);
            }

            var booking = new AmenityBooking
            {
                ResidentId = resident.ResidentId,
                AmenityId = amenityId,
                BookingDate = bookingDate.Date,
                StartTime = startTime,
                EndTime = endTime,
                Status = "Confirmed"
            };

            _context.AmenityBookings.Add(booking);

            await _context.SaveChangesAsync();

            return RedirectToAction("MyBookings");
        }

        // My Bookings
        public async Task<IActionResult> MyBookings()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return View(new List<AmenityBooking>());
            }

            var bookings = await _context.AmenityBookings
                .Include(b => b.Amenity)
                .Where(b => b.ResidentId == resident.ResidentId)
                .OrderByDescending(b => b.BookingDate)
                .ThenByDescending(b => b.StartTime)
                .ToListAsync();

            return View(bookings);
        }
        // Amenities End

        // Polls Start
        public async Task<IActionResult> Polls()
        {
            var polls = await _context.Polls
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(polls);
        }

        // Vote
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote(
    int pollId,
    string selectedOption)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var poll = await _context.Polls
                .FirstOrDefaultAsync(p => p.PollId == pollId && p.IsActive);

            if (poll == null)
            {
                return NotFound();
            }

            var alreadyVoted = await _context.PollVotes
                .AnyAsync(v =>
                    v.PollId == pollId &&
                    v.ResidentId == resident.ResidentId);

            if (alreadyVoted)
            {
                TempData["Error"] = "You have already voted in this poll.";
                return RedirectToAction("Polls");
            }

            var validOptions = poll.Options
                .Split(',')
                .Select(o => o.Trim())
                .ToList();

            if (!validOptions.Contains(selectedOption))
            {
                TempData["Error"] = "Invalid voting option.";
                return RedirectToAction("Polls");
            }

            var vote = new PollVote
            {
                PollId = pollId,
                ResidentId = resident.ResidentId,
                SelectedOption = selectedOption,
                VotedAt = DateTime.Now
            };

            _context.PollVotes.Add(vote);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Your vote has been recorded.";

            return RedirectToAction("Polls");
        }
        // Polls End

        // Emergency Start
        public async Task<IActionResult> EmergencyContacts()
        {
            var contacts = await _context.EmergencyContacts
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(contacts);
        }

        // Emergency End

        // Vehicle Start
        public async Task<IActionResult> Vehicles()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return View(new List<Vehicle>());
            }

            var vehicles = await _context.Vehicles
                .Where(v => v.ResidentId == resident.ResidentId)
                .OrderBy(v => v.VehicleType)
                .ToListAsync();

            return View(vehicles);
        }
        [HttpGet]
        public IActionResult AddVehicle()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVehicle(
            string vehicleType,
            string make,
            string model,
            string registrationNumber,
            string? color)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            if (string.IsNullOrWhiteSpace(vehicleType) ||
                string.IsNullOrWhiteSpace(make) ||
                string.IsNullOrWhiteSpace(model) ||
                string.IsNullOrWhiteSpace(registrationNumber))
            {
                ViewBag.Error = "Vehicle type, make, model and registration number are required.";
                return View();
            }

            var vehicle = new Vehicle
            {
                ResidentId = resident.ResidentId,
                VehicleType = vehicleType,
                Make = make,
                Model = model,
                RegistrationNumber = registrationNumber,
                Color = color
            };

            _context.Vehicles.Add(vehicle);

            await _context.SaveChangesAsync();

            return RedirectToAction("Vehicles");
        }

        [HttpGet]
        public async Task<IActionResult> EditVehicle(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v =>
                    v.VehicleId == id &&
                    v.ResidentId == resident.ResidentId);

            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVehicle(
            int id,
            string vehicleType,
            string make,
            string model,
            string registrationNumber,
            string? color)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v =>
                    v.VehicleId == id &&
                    v.ResidentId == resident.ResidentId);

            if (vehicle == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(vehicleType) ||
                string.IsNullOrWhiteSpace(make) ||
                string.IsNullOrWhiteSpace(model) ||
                string.IsNullOrWhiteSpace(registrationNumber))
            {
                ViewBag.Error =
                    "Vehicle type, make, model and registration number are required.";

                return View(vehicle);
            }

            vehicle.VehicleType = vehicleType;
            vehicle.Make = make;
            vehicle.Model = model;
            vehicle.RegistrationNumber = registrationNumber;
            vehicle.Color = color;

            await _context.SaveChangesAsync();

            return RedirectToAction("Vehicles");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v =>
                    v.VehicleId == id &&
                    v.ResidentId == resident.ResidentId);

            if (vehicle == null)
            {
                return NotFound();
            }

            _context.Vehicles.Remove(vehicle);

            await _context.SaveChangesAsync();

            return RedirectToAction("Vehicles");
        }
        // Vehicle End

        // Payments Start
        [HttpGet]
        public async Task<IActionResult> PayBill(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var bill = await _context.MaintenanceBills
                .FirstOrDefaultAsync(b =>
                    b.BillId == id &&
                    b.FlatId == resident.FlatId);

            if (bill == null)
            {
                return NotFound();
            }

            if (bill.PaymentStatus == "Paid")
            {
                return RedirectToAction("BillDetails", new { id = bill.BillId });
            }

            return View(bill);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPayment(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var bill = await _context.MaintenanceBills
                .FirstOrDefaultAsync(b =>
                    b.BillId == id &&
                    b.FlatId == resident.FlatId);

            if (bill == null)
            {
                return NotFound();
            }

            if (bill.PaymentStatus == "Paid")
            {
                return RedirectToAction("PaymentSuccess", new { id = bill.BillId });
            }

            // Simulated payment
            bill.PaymentStatus = "Paid";

            await _context.SaveChangesAsync();

            return RedirectToAction("PaymentSuccess", new
            {
                id = bill.BillId
            });
        }

        public async Task<IActionResult> PaymentSuccess(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var bill = await _context.MaintenanceBills
                .FirstOrDefaultAsync(b =>
                    b.BillId == id &&
                    b.FlatId == resident.FlatId);

            if (bill == null)
            {
                return NotFound();
            }

            return View(bill);
        }
        // Recipts
        public async Task<IActionResult> DownloadReceipt(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.UserId == user.Id);

            if (resident == null)
            {
                return RedirectToAction("MyFlat");
            }

            var bill = await _context.MaintenanceBills
                .FirstOrDefaultAsync(b =>
                    b.BillId == id &&
                    b.FlatId == resident.FlatId);

            if (bill == null)
            {
                return NotFound();
            }

            if (bill.PaymentStatus != "Paid")
            {
                return BadRequest("Receipt is only available for paid bills.");
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);

                    page.Header()
                        .Text("SmartSociety")
                        .FontSize(24)
                        .Bold();

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Item()
                                .Text("Maintenance Payment Receipt")
                                .FontSize(20)
                                .Bold();

                            column.Item()
                                .PaddingTop(20)
                                .Text($"Bill ID: #{bill.BillId}");

                            column.Item()
                                .Text($"Due Date: {bill.DueDate:dd MMM yyyy}");

                            column.Item()
                                .Text("Payment Status: PAID");

                            column.Item()
                                .PaddingTop(20)
                                .LineHorizontal(1);

                            column.Item()
                                .PaddingTop(15)
                                .Text($"Water Charges: Rs. {bill.WaterCharges:N2}");

                            column.Item()
                                .Text($"Security Charges: Rs. {bill.SecurityCharges:N2}");

                            column.Item()
                                .Text($"Repair Charges: Rs. {bill.RepairCharges:N2}");

                            column.Item()
                                .PaddingTop(15)
                                .LineHorizontal(1);

                            column.Item()
                                .PaddingTop(15)
                                .Text($"Total Amount Paid: Rs. {bill.AmountDue:N2}")
                                .FontSize(16)
                                .Bold();

                            column.Item()
                                .PaddingTop(30)
                                .Text("")
                                .FontSize(10);
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("SmartSociety - Digital Community Management System")
                        .FontSize(9);
                });
            });

            var pdfBytes = document.GeneratePdf();

            return File(
                pdfBytes,
                "application/pdf",
                $"SmartSociety-Receipt-{bill.BillId}.pdf");
        }

        // Payments End

    }



}
