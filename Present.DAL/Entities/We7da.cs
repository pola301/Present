using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.DAL.Entities
{
    public class We7da
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Kada> Kada { get; set; }
        public ICollection<Kashaf> Kashafin { get; set; }
        public ICollection<AttendenceSession> Sessions { get; set; }
    }
}
