using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]
    [Route("Admin/[controller]/[action]")]
    public class SubscriberController : Controller
    {
        private readonly DataContext _dataContext;
        public SubscriberController(DataContext context)
        {
            _dataContext = context;
        }


        // GET: Admin/Subscriber
        public IActionResult Index()
        {
            var subscribers = _dataContext.Subscribers
                                      .OrderByDescending(s => s.CreatedAt)
                                      .ToList();
            return View(subscribers);
        }

        // GET: Admin/Subscriber/Delete/5
        public IActionResult Delete(int id)
        {
            var subscriber = _dataContext.Subscribers.Find(id);
            if (subscriber == null)
            {
                return NotFound();
            }
            return View(subscriber);
        }

        // POST: Admin/Subscriber/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var subscriber = _dataContext.Subscribers.Find(id);
            if (subscriber != null)
            {
                _dataContext.Subscribers.Remove(subscriber);
                _dataContext.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
