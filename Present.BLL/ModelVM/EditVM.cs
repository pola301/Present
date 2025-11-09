using Microsoft.AspNetCore.Http;
using Present.DAL.Entities;
using Present.BLL.Validation;
using System.ComponentModel.DataAnnotations;

namespace Present.BLL.ModelVM
{
    public class EditVM
    {
        public string Id { get; set; }
        [CustomNameUnique]
        [Required(ErrorMessage = "Name is required")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Name Exceeded the limit")]
        public string Name { get; set; }
        public DateTime Birthday { get; set; }
        public IFormFile Image { get; set; }
        public int We7daId { get; set; }
        public We7da? we7Da { get; set; }
        public EditVM() { }
    }
}
