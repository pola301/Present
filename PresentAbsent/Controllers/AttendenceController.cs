using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Present.BLL.Services.Abstraction;
using Present.BLL.Services.Implementation;
using Present.DAL.Database;
using Present.DAL.Entities;

namespace PresentAbsent.Controllers
{
    public class AttendenceController : Controller
    {
        private readonly IAttendenceRecordSer _attendanceService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Kada> _userManager;

        public AttendenceController(UserManager<Kada> userManager,IAttendenceRecordSer attendanceService,ApplicationDbContext context)
        {
            _attendanceService = attendanceService;
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> StartSession()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            int we7daId = currentUser.We7daId;
            var createdBy = currentUser.UserName ?? "System";

            var session = await _attendanceService.StartSessionAsync(we7daId, createdBy);
            var firstKashaf = await _attendanceService.GetNextKashafAsync(session.Id);

            ViewData["SessionId"] = session.Id;

            return View("Mark", firstKashaf);
        }

        [HttpPost]
        public async Task<IActionResult> Mark(int sessionId, int kashafId, bool isPresent)
        {
            if (sessionId == 0)
                throw new Exception("SessionId is invalid!");

            var status = isPresent ? AttendenceRecord.Status.Present : AttendenceRecord.Status.Absent;

            // نسجل الحضور
            await _attendanceService.MarkAttendanceAsync(sessionId, kashafId, status);

            // نجيب الكشاف التالي
            var nextKashaf = await _attendanceService.GetNextKashafAsync(sessionId);

            if (nextKashaf == null)
            {
                // نحتفظ بالـsessionId عشان زر عرض الملخص في Done View
                ViewData["SessionId"] = sessionId;

                return View("Done"); // خلص الكل
            }
            else
            {
                ViewData["SessionId"] = sessionId; // لازم كمان في حال كان فيه كشاف بعده
                return View("Mark", nextKashaf);
            }
        }


        public async Task<IActionResult> Summary(int sessionId)
        {
            var session = await _context.Sessions
                .Include(s => s.We7Da)
                .Include(s => s.Records)
                .ThenInclude(r => r.Kashaf)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                return NotFound("Session not found!");

            return View(session);
        }
    }
}
