using Present.BLL.Validation;
using Present.DAL.Entities;

namespace Present.BLL.ModelVM;

public class LoginVM
{
    [CustomEmailValidation]
    public string Email { get; set; }
    [CustomPasswordValidation]
    public string Password { get; set; }
    public LoginVM() { }
}
