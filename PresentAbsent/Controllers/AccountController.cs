using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Present.DAL.Database;
using Present.DAL.Entities;
using Present.BLL.ModelVM;
public class AccountController : Controller
{
    private readonly UserManager<Kada> _userManager;
    private readonly SignInManager<Kada> _signInManager;
    private readonly ApplicationDbContext _db;

    public AccountController(UserManager<Kada> userManager, SignInManager<Kada> signInManager, ApplicationDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        ViewBag.We7dat = await _db.We7da.ToListAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVM model)
    {
        ViewBag.We7dat = await _db.We7da.ToListAsync();

        if (!ModelState.IsValid)
            return View(model);

        // تحقق إن الوحدة موجودة
        var we7daExists = await _db.We7da.AnyAsync(w => w.Id == model.We7daId);
        if (!we7daExists)
        {
            ModelState.AddModelError("We7daId", "الوحدة المختارة غير موجودة");
            return View(model);
        }

        var user = new Kada
        {
            UserName = model.Email,
            Email = model.Email,
            Name = model.Name,
            Role = "Kada",
            We7daId = model.We7daId
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("StartSession", "Attendence");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);

        return View(model);
    }

    // GET: Login
    [HttpGet]
    public IActionResult Login() => View();

    // POST: Login
    [HttpPost]
    public async Task<IActionResult> Login(LoginVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);

        if (result.Succeeded)
            return RedirectToAction("StartSession", "Attendence");

        ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة");
        return View(model);
    }

    // Logout
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }
}
