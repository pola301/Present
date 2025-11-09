using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Present.BLL.Helper;
using Present.BLL.ModelVM;
using Present.BLL.Services.Abstraction;
using Present.DAL.Database;
using Present.DAL.Entities;

namespace PresentAbsent.Controllers
{
    public class KashafController : Controller
    {
        private readonly IKashafService _service;
        private readonly IWebHostEnvironment _env;
        private readonly ApplicationDbContext _context;
        public KashafController(IKashafService service, IWebHostEnvironment env,ApplicationDbContext context)
        {
            _service = service;
            _env = env;
            _context = context;
        }

        // 🟢 عرض كل الكشافين
        public async Task<IActionResult> Index()
        {
            var kashafeen = await _service.GetAllAsync();
            return View(kashafeen);
        }
        public async Task<IActionResult> Details(int id)
        {
            var kashaf = await _context.Kashaf
            .Include(k => k.we7Da) // 👈 مهم جدًا
            .FirstOrDefaultAsync(k => k.Id == id);
            return View(kashaf);
        }

        // 🟢 عرض صفحة الإضافة
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.We7dat = await _context.We7da.ToListAsync();
            return View(new CreateVM());
        }

        // 🟢 تنفيذ الإضافة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.We7dat = new SelectList(await _context.We7da.ToListAsync(), "Id", "Name");
                return View(vm);
            }

            var imagePath = SaveImage(vm.Image);

            var kashaf = new Kashaf
            {
                Name = vm.Name,
                Birthday = vm.Birthday,
                We7daId = vm.We7daId,
                ImageUrl = imagePath
            };

            await _service.AddAsync(kashaf);
            return RedirectToAction(nameof(Index));
        }

        // 🟡 عرض صفحة التعديل
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var kashaf = await _service.GetByIdAsync(id);
            if (kashaf == null) return NotFound();

            ViewBag.We7dat = new SelectList(await _context.We7da.ToListAsync(), "Id", "Name");

            var vm = new EditVM
            {
                Id = kashaf.Id.ToString(),
                Name = kashaf.Name,
                Birthday = kashaf.Birthday,
                We7daId = kashaf.We7daId
            };

            return View(vm);
        }


        // 🟡 تنفيذ التعديل
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.We7dat = new SelectList(await _context.We7da.ToListAsync(), "Id", "Name");
                return View(vm);
            }

            var existing = await _service.GetByIdAsync(int.Parse(vm.Id));
            if (existing == null) return NotFound();

            existing.Name = vm.Name;
            existing.Birthday = vm.Birthday;
            existing.We7daId = vm.We7daId;

            if (vm.Image != null)
            {
                if (!string.IsNullOrEmpty(existing.ImageUrl))
                {
                    var oldFileName = Path.GetFileName(existing.ImageUrl);
                    Upload.RemoveFile("images/kashafeen", oldFileName);
                }

                existing.ImageUrl = SaveImage(vm.Image);
            }

            await _service.UpdateAsync(existing);
            return RedirectToAction(nameof(Index));
        }

        // 🔴 حذف كشاف
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // ⚙️ دالة داخلية لحفظ الصورة
        private string SaveImage(IFormFile image)
        {
            if (image == null) return null;

            // folder name داخل wwwroot
            string folder = "images/kashafeen";

            // استخدم الـ Upload helper
            return Upload.UploadFile(folder, image);
        }
    }
}
