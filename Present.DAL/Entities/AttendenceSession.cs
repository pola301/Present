using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.DAL.Entities
{
    public class AttendenceSession
    {
        public int Id { get; set; }
        [ForeignKey("We7da")]
        public int We7daId { get; set; }
        public DateTime date { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; }
        public We7da We7Da { get; set; }
        public ICollection<AttendenceRecord> Records { get; set; }
    }
}
