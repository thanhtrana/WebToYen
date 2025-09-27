using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Controllers;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CompanyInfoController : Controller
    {
        private readonly DataContext _dataContext;
        private readonly IWebHostEnvironment _env;

        public CompanyInfoController(DataContext context, IWebHostEnvironment env)
        {
            _dataContext = context;
            _env = env;
        }

        // GET: Admin/CompanyInfo
        public async Task<IActionResult> Index()
        {
            var company = await _dataContext.CompanyInfos.Include(c => c.Stores).FirstOrDefaultAsync();
            return View(company);

        }

        // GET: Admin/CompanyInfo/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/CompanyInfo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompanyInfo model, IFormFile LogoFile, IFormFile LogoBCTFile)
        {
            if (ModelState.IsValid)
            {
                var uploadPath = Path.Combine(_env.WebRootPath, "media/companys");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                // Logo
                if (LogoFile != null && LogoFile.Length > 0)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(LogoFile.FileName);
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await LogoFile.CopyToAsync(stream);
                    }

                    model.Logo = "/media/companys/" + fileName;
                }

                // Logo BCT
                if (LogoBCTFile != null && LogoBCTFile.Length > 0)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(LogoBCTFile.FileName);
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await LogoBCTFile.CopyToAsync(stream);
                    }

                    model.LogoBCT = "/media/companys/" + fileName;
                }

                _dataContext.Add(model);
                await _dataContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/CompanyInfo/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var company = await _dataContext.CompanyInfos.FindAsync(id);
            if (company == null) return NotFound();
            return View(company);
        }

        // POST: Admin/CompanyInfo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CompanyInfo model, IFormFile LogoFile, IFormFile LogoBCTFile)
        {
            if (id != model.Id) return NotFound();

            var company = await _dataContext.CompanyInfos.FindAsync(id);
            if (company == null) return NotFound();

            if (ModelState.IsValid)
            {
                var uploadPath = Path.Combine(_env.WebRootPath, "media/companys");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                // Nếu có logo mới
                if (LogoFile != null && LogoFile.Length > 0)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(LogoFile.FileName);
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await LogoFile.CopyToAsync(stream);
                    }

                    company.Logo = "/media/companys/" + fileName;
                }

                // Nếu có logo BCT mới
                if (LogoBCTFile != null && LogoBCTFile.Length > 0)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(LogoBCTFile.FileName);
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await LogoBCTFile.CopyToAsync(stream);
                    }

                    company.LogoBCT = "/media/companys/" + fileName;
                }

                // Cập nhật field text
                company.CompanyName = model.CompanyName;
                company.Address = model.Address;
                company.TaxCode = model.TaxCode;
                company.Phone = model.Phone;
                company.Email = model.Email;

                _dataContext.Update(company);
                await _dataContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/CompanyInfo/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var company = await _dataContext.CompanyInfos.FindAsync(id);
            if (company == null) return NotFound();

            _dataContext.CompanyInfos.Remove(company);
            await _dataContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
