using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Present.DAL.Entities
{
    public class AttendenceRecord
    {
        public int Id { get; set; }

        public int SessionId { get; set; }
        public int KashafId { get; set; }

        public Status AttendanceStatus { get; set; }

        public Kashaf Kashaf { get; set; }
        public AttendenceSession Session { get; set; }

        public enum Status
        {
            Absent,
            Present
        }
    }

}

