using Present.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.BLL.Services.Abstraction
{
    public interface IAttendenceRecordSer
    {
        Task<IEnumerable<Kashaf>> GetKashafinByWe7daAsync(int we7daId);
        Task<AttendenceSession> StartSessionAsync(int we7daId, string createdBy);
        Task MarkAttendanceAsync(int sessionId, int kashafId, AttendenceRecord.Status status);
        Task<Kashaf> GetNextKashafAsync(int sessionId);
        Task<Kashaf?> MarkAttendanceAndGetNextAsync(int sessionId, int kashafId, AttendenceRecord.Status status);
    }
}
