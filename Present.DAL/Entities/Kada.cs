using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;


namespace Present.DAL.Entities
{
    public class Kada : IdentityUser
    {
        public string Name { get; set; }
        public string Role {  get; set; }
        [ForeignKey("We7da")]
        public int We7daId { get; set; }
        public We7da We7da { get; set; }
    }
}
