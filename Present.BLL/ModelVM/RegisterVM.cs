using Present.BLL.Validation;
using Present.DAL.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Present.BLL.ModelVM;

public class RegisterVM
{
    public string Name { get; set; }
    [CustomEmailValidation]
    public string Email { get; set; }
    [CustomPasswordValidation]
    public string Password { get; set; }
    public int We7daId { get; set; }
}
