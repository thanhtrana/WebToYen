using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebToYen.Controllers;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]
    public class FooterLinkController : Controller
    {
        private readonly DataContext _dataContext;

        public FooterLinkController(DataContext context)
        {
            _dataContext = context;
        }

        // GET: Admin/FooterLink
        public IActionResult Index()
        {
            var links = _dataContext.FooterLinks.OrderBy(l => l.Order).ToList();
            return View(links);
        }

        // GET: Admin/FooterLink/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FooterLink link)
        {
            if (ModelState.IsValid)
            {
                _dataContext.FooterLinks.Add(link);
                _dataContext.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(link);
        }

        // GET: Admin/FooterLink/Edit/5
        public IActionResult Edit(int id)
        {
            var link = _dataContext.FooterLinks.Find(id);
            if (link == null) return NotFound();
            return View(link);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FooterLink link)
        {
            if (ModelState.IsValid)
            {
                _dataContext.FooterLinks.Update(link);
                _dataContext.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(link);
        }

        // GET: Admin/FooterLink/Delete/5
        public IActionResult Delete(int id)
        {
            var link = _dataContext.FooterLinks.Find(id);
            if (link == null) return NotFound();
            _dataContext.FooterLinks.Remove(link);
            _dataContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }

}
