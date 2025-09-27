using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Repository;

namespace WebToYen.ViewComponents
{
    public class CustomerReviewsHomeViewComponent : ViewComponent
    {
        private readonly DataContext _dataContext;

        public CustomerReviewsHomeViewComponent(DataContext context)
        {
            _dataContext = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Lấy 4 review mới nhất hoặc nổi bật
            var reviews = await _dataContext.CustomerReviews
                                        .OrderByDescending(r => r.Id)
                                        .Take(4)
                                        .ToListAsync();

            return View(reviews);
        }
    }
}
