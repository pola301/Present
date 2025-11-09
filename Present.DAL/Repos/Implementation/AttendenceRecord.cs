using Microsoft.EntityFrameworkCore;
using Present.DAL.Database;
using Present.DAL.Entities;
using Present.DAL.Repos.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.DAL.Repos.Implementation
{
    public class AttendenceRecordRepo : IAttendenceRecord
    {
        private readonly ApplicationDbContext _context;

        public AttendenceRecordRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Kashaf>> GetKashafinByWe7daAsync(int we7daId)
        {
            return await _context.Kashaf.Where(w => w.We7daId == we7daId).ToListAsync();
        }

        public async Task<Kashaf> GetNextKashafAsync(int sessionId)
        {
            var session = await _context.Sessions
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                throw new Exception("Session not found");

            // IDs الكشافين اللي اتسجلوا بالفعل في الـSession ده
            var attendedIds = await _context.Records
                .Where(r => r.SessionId == sessionId)
                .Select(r => r.KashafId)
                .ToListAsync();

            // أول كشاف في الوحدة لسه ما اتسجلش
            var nextKashaf = await _context.Kashaf
                .Where(k => k.We7daId == session.We7daId && !attendedIds.Contains(k.Id))
                .OrderBy(k => k.Id)
                .FirstOrDefaultAsync();

            return nextKashaf; // ممكن يكون null لو خلص الكل
        }

        public async Task MarkAttendanceAsync(int sessionId, int kashafId, Entities.AttendenceRecord.Status status)
        {
            var record = new AttendenceRecord
            {
                SessionId = sessionId,
                KashafId = kashafId,
                AttendanceStatus = status
            };

            _context.Records.Add(record);
            await _context.SaveChangesAsync();
        }

        public async Task<AttendenceSession> StartSessionAsync(int we7daId, string createdBy)
        {
            // اتأكد إن الوحدة موجودة قبل أي حفظ
            var we7daExists = await _context.We7da.AnyAsync(w => w.Id == we7daId);
            if (!we7daExists)
                throw new Exception("Selected We7da does not exist!");

            var session = new AttendenceSession
            {
                We7daId = we7daId,
                CreatedBy = createdBy,
                date = DateTime.Now
            };

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            return session;
        }
    }
}
