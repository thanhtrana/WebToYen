using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.ViewComponents
{
    public class MessagesViewComponent : ViewComponent
    {
        private readonly DataContext _context;
        public MessagesViewComponent(DataContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var messages = await _context.Contacts
                .Where(c => !c.IsHandled)
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToListAsync();

            return View(messages); // sẽ tìm tới Views/Shared/Components/Messages/Default.cshtml
        }
    }
}
