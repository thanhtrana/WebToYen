using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Repository;
using WebToYen.Models;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class StoreLocationController : Controller
    {
        private readonly DataContext _context;

        public StoreLocationController(DataContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var stores = await _context.StoreLocations.Include(s => s.CompanyInfo).ToListAsync();
            return View(stores);
        }

        public IActionResult Create()
        {
            ViewBag.CompanyInfos = _context.CompanyInfos.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StoreLocation model)
        {
            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CompanyInfos = _context.CompanyInfos.ToList();
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var store = await _context.StoreLocations.FindAsync(id);
            if (store == null) return NotFound();

            ViewBag.CompanyInfos = _context.CompanyInfos.ToList();
            return View(store);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StoreLocation model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CompanyInfos = _context.CompanyInfos.ToList();
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var store = await _context.StoreLocations.FindAsync(id);
            if (store != null)
            {
                _context.StoreLocations.Remove(store);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
