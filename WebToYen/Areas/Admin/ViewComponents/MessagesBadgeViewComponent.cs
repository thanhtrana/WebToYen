using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.ViewComponents
{
    public class MessagesBadgeViewComponent : ViewComponent
    {

        private readonly DataContext _context;
        public MessagesBadgeViewComponent(DataContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Đếm số liên hệ chưa xử lý
            var unreadCount = await _context.Contacts.CountAsync(c => !c.IsHandled);

            // Trả về view kèm model int (số lượng)
            return View(unreadCount);
        }



    }
}
