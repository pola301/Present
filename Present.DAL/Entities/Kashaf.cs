using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Present.DAL.Entities
{
    public class Kashaf
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public DateTime Birthday { get; set; }
        [ForeignKey("we7da")]
        public int We7daId { get; set; }
        public We7da we7Da { get; set; }
        public ICollection<AttendenceRecord> AttendenceRecords { get; set; }
    }
}
