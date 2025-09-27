using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.ViewComponents
{
    public class NotificationsViewComponent :ViewComponent
    {

        private readonly DataContext _context;
        public NotificationsViewComponent(DataContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View(orders); // sẽ tìm tới Views/Shared/Components/Notifications/Default.cshtml
        }
    }
        


}
