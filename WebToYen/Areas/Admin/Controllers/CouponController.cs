using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{


    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]
    [Route("Admin/[controller]/[action]")]

    public class CouponController : Controller
    {


        private readonly DataContext _dataContext;



        public CouponController(DataContext context)
        {
            _dataContext = context;


        }

        // GET: Promotion
        public async Task<IActionResult> Index()
        {
            var promotions = await _dataContext.Promotions.ToListAsync();
            return View(promotions);
        }

        // GET: Promotion/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Promotion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Promotion promotion)
        {
            if (ModelState.IsValid)
            {
                promotion.IsActive = promotion.StartDate <= DateTime.Now && promotion.EndDate >= DateTime.Now;
                _dataContext.Add(promotion);
                await _dataContext.SaveChangesAsync();
                TempData["Success"] = "Tạo mã khuyến mãi thành công!";
                return RedirectToAction(nameof(Index));

            }
            return View(promotion);
        }

        // GET: Promotion/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var promotion = await _dataContext.Promotions.FindAsync(id);
            if (promotion == null)
            {
                return NotFound();
            }
            return View(promotion);
        }

        // POST: Promotion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Promotion promotion)
        {
            if (id != promotion.PromotionId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    promotion.IsActive = promotion.StartDate <= DateTime.Now && promotion.EndDate >= DateTime.Now;
                    _dataContext.Update(promotion);
                    await _dataContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_dataContext.Promotions.Any(e => e.PromotionId == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(promotion);
        }

        // GET: Promotion/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var promotion = await _dataContext.Promotions.FindAsync(id);
            if (promotion == null)
                return NotFound();

            _dataContext.Promotions.Remove(promotion);
            await _dataContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
