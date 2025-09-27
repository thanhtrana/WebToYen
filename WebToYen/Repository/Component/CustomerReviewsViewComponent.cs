using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebToYen.Repository.Component
{


    public class CustomerReviewsViewComponent: ViewComponent
    {



        private readonly DataContext _dataContextt;
        public CustomerReviewsViewComponent(DataContext context)
        {
            _dataContextt = context;
        }


        public async Task<IViewComponentResult> InvokeAsync()
        {
            var reviews = await _dataContextt.CustomerReviews
                .OrderByDescending(r => r.CreatedAt)
                .Take(6) // chỉ lấy 6 review gần nhất
                .ToListAsync();

            return View(reviews);
        }


    }
}
