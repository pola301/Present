using Present.BLL.Services.Abstraction;
using Present.DAL.Entities;
using Present.DAL.Repos.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.BLL.Services.Implementation
{
    public class AttendenceRecordSer : IAttendenceRecordSer
    {
        private readonly IAttendenceRecord _record;
        public AttendenceRecordSer(IAttendenceRecord record)
        {
            _record = record;
        }
        /// <summary>
        /// يبدأ جلسة حضور جديدة
        /// </summary>
        public async Task<AttendenceSession> StartSessionAsync(int we7daId, string createdBy)
        {
            return await _record.StartSessionAsync(we7daId, createdBy);
        }

        /// <summary>
        /// تسجيل حضور أو غياب كشاف ثم جلب الكشاف اللي بعده
        /// </summary>
        public async Task<Kashaf?> MarkAttendanceAndGetNextAsync(int sessionId, int kashafId, AttendenceRecord.Status status)
        {
            // 1. سجل حضور أو غياب
            await _record.MarkAttendanceAsync(sessionId, kashafId, status);

            // 2. رجّع الكشاف اللي بعده
            var nextKashaf = await _record.GetNextKashafAsync(sessionId);
            return nextKashaf;
        }

        /// <summary>
        /// جلب جميع الكشافين في وحدة معينة
        /// </summary>
        public async Task<IEnumerable<Kashaf>> GetKashafinByWe7daAsync(int we7daId)
        {
            return await _record.GetKashafinByWe7daAsync(we7daId);
        }

        /// <summary>
        /// جلب الكشاف القادم بدون تسجيل حضور
        /// </summary>
        public async Task<Kashaf?> GetNextKashafAsync(int sessionId)
        {
            return await _record.GetNextKashafAsync(sessionId);
        }

        public async Task MarkAttendanceAsync(int sessionId, int kashafId, AttendenceRecord.Status status)
        {
            // استدعي الريبو لتسجيل الحضور
            await _record.MarkAttendanceAsync(sessionId, kashafId, status);
        }
    }
}
