using Microsoft.AspNetCore.Http;
using Present.BLL.Validation;
using Present.DAL.Entities;
using System.ComponentModel.DataAnnotations;

namespace Present.BLL.ModelVM
{
    public class CreateVM
    {
        [CustomNameUnique]
        [Required(ErrorMessage ="Name is required")]
        [MinLength(2,ErrorMessage ="Name must be at least 2 characters")]
        [MaxLength(50,ErrorMessage ="Name Exceeded the limit")]
        public string Name { get; set; }
        public DateTime Birthday { get; set; }
        public IFormFile Image { get; set; }
        public int We7daId { get; set; }
        public We7da? we7Da { get; set; }
        public CreateVM() { }
    }
}
