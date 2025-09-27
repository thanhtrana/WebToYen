using Microsoft.AspNetCore.Hosting; // cần thiết để dùng IWebHostEnvironment
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using WebToYen.Models;
using WebToYen.Models.ViewModel;
using WebToYen.Repository;
using X.PagedList;
using X.PagedList.Extensions;
using X.PagedList.Mvc.Core;


namespace WebToYen.Controllers
{
    public class ProductController : Controller
    {
        private readonly DataContext _dataContext;
        private readonly IWebHostEnvironment _env; // khai báo biến

        public ProductController(DataContext context)
        {
            _dataContext = context;
        }



        public async Task<IActionResult> Category(int id, string? sortOrder, int? categoryId, string? priceRange)
        {
            ViewBag.CurrentCategoryId = id;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.CurrentPriceRange = priceRange;

            // Lấy danh mục được chọn
            var selectedCategory = await _dataContext.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
            if (selectedCategory == null)
            {
                return NotFound();
            }

            // Danh sách ID danh mục để lọc sản phẩm
            List<int> categoryIds;
            if (selectedCategory.ParentId == null)
            {
                categoryIds = await _dataContext.Categories
                    .Where(c => c.ParentId == id)
                    .Select(c => c.CategoryId)
                    .ToListAsync();

                categoryIds.Add(id); // Thêm danh mục cha
            }
            else
            {
                categoryIds = new List<int> { id };
            }

            // Khởi tạo truy vấn
            var productsQuery = _dataContext.Products
                .Include(p => p.ProductImages)
                .Where(p => categoryIds.Contains(p.CategoryId));

            // ✅ Lọc theo khoảng giá
            if (!string.IsNullOrEmpty(priceRange))
            {
                var parts = priceRange.Split('-');
                if (parts.Length == 2 &&
                    decimal.TryParse(parts[0], out decimal min) &&
                    decimal.TryParse(parts[1], out decimal max))
                {
                    productsQuery = productsQuery.Where(p => p.Price >= min && p.Price <= max);
                }
            }

            // ✅ Áp dụng sắp xếp
            productsQuery = sortOrder switch
            {
                "price-ascending" => productsQuery.OrderBy(p => p.Price),
                "price-descending" => productsQuery.OrderByDescending(p => p.Price),
                "title-ascending" => productsQuery.OrderBy(p => p.Name),
                "title-descending" => productsQuery.OrderByDescending(p => p.Name),
                _ => productsQuery.OrderBy(p => p.ProductId)
            };

            var products = await productsQuery.ToListAsync();
            return View(products);
        }


        public async Task<IActionResult> CategoryByParent(int id, string? sortOrder, string? priceRange)

        {
            // Lấy category cha
            var parentCategory = await _dataContext.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (parentCategory == null)
            {
                return NotFound();
            }

            // Lấy tất cả danh mục con của cha (đệ quy)
            var categoryIds = await _dataContext.Categories
                .Where(c => c.CategoryId == id || c.ParentId == id)
                .Select(c => c.CategoryId)
                .ToListAsync();
            //var categoryIds = GetAllCategoryIds(id, allCategories);

            // Query sản phẩm trong các category đó
            var productsQuery = _dataContext.Products
                .Include(p => p.ProductImages)
                .Where(p => categoryIds.Contains(p.CategoryId));

            // Lọc theo giá
            if (!string.IsNullOrEmpty(priceRange))
            {
                var parts = priceRange.Split('-');
                if (parts.Length == 2 &&
                    decimal.TryParse(parts[0], out decimal min) &&
                    decimal.TryParse(parts[1], out decimal max))
                {
                    productsQuery = productsQuery.Where(p => p.Price >= min && p.Price <= max);
                }
            }

            // Sắp xếp
            productsQuery = sortOrder switch
            {
                "price-ascending" => productsQuery.OrderBy(p => p.Price),
                "price-descending" => productsQuery.OrderByDescending(p => p.Price),
                "title-ascending" => productsQuery.OrderBy(p => p.Name),
                "title-descending" => productsQuery.OrderByDescending(p => p.Name),
                _ => productsQuery.OrderBy(p => p.ProductId)
            };

            var products = await productsQuery.ToListAsync();

            // Truyền qua View
            ViewBag.ParentCategory = parentCategory;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.CurrentPriceRange = priceRange;

            return View("Category", products); // reuse lại Category.cshtml
        }




        public IActionResult Index()

        {
            return View();
        }



        private List<int> GetAllCategoryIds(int categoryId, List<Category> allCategories)
        {
            var ids = new List<int> { categoryId };

            var children = allCategories.Where(c => c.ParentId == categoryId).ToList();
            foreach (var child in children)
            {
                ids.AddRange(GetAllCategoryIds(child.CategoryId, allCategories));
            }

            return ids;
        }

        public IActionResult All(int? categoryId, string priceRange, string sortOrder, int page = 1)
        {
            int pageSize = 12;
            var products = _dataContext.Products
                .Include(p => p.ProductImages)
                .AsQueryable();


            // ✅ Category filter
            if (categoryId.HasValue)
            {
                var allCategories = _dataContext.Categories.ToList();
                var categoryIds = GetAllCategoryIds(categoryId.Value, allCategories);

                products = products.Where(p => categoryIds.Contains(p.CategoryId));
            }

            // ✅ Price filter
            if (!string.IsNullOrEmpty(priceRange))
            {
                var parts = priceRange.Split('-');
                if (parts.Length == 2)
                {
                    decimal min = decimal.Parse(parts[0]);
                    decimal max = decimal.Parse(parts[1]);
                    products = products.Where(p => p.Price >= min && p.Price <= max);
                }
            }

            // ✅ Sort
            ViewBag.CurrentSortOrder = sortOrder;
            switch (sortOrder)
            {
                case "price-ascending":
                    products = products.OrderBy(p => p.Price);
                    break;
                case "price-descending":
                    products = products.OrderByDescending(p => p.Price);
                    break;
                case "title-ascending":
                    products = products.OrderBy(p => p.Name);
                    break;
                case "title-descending":
                    products = products.OrderByDescending(p => p.Name);
                    break;
                default:
                    products = products.OrderByDescending(p => p.CreatedAt);
                    break;
            }

            // ✅ Lưu trạng thái filter để View dùng lại khi build link
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentPriceRange = priceRange;
            ViewBag.CurrentSortOrder = sortOrder;

            // ✅ Price ranges để đưa ra view (min-max)
            ViewBag.PriceRanges = new List<(string Label, string Value)>
    {
        ("Dưới 500.000₫", "0-500000"),
        ("500.000₫ - 1.000.000₫", "500000-1000000"),
        ("1.000.000₫ - 2.000.000₫", "1000000-2000000"),
        ("2.000.000₫ - 5.000.000₫", "2000000-5000000"),
        ("Trên 5.000.000₫", "5000000-999999999")
    };

            // ✅ Build cây category để filter trong sidebar
            var categories = _dataContext.Categories.ToList();
            var categoryTree = categories
                .Where(c => c.ParentId == null)
                .Select(c => BuildCategoryTree(c, categories))
                .ToList();
            ViewBag.Categories = categoryTree;

            // ✅ Pagination
            var pagedProducts = products.ToPagedList(page, pageSize);



            return View(pagedProducts);
        }

        private Category BuildCategoryTree(Category category, List<Category> allCategories)
        {
            category.SubCategories = allCategories
                .Where(c => c.ParentId == category.CategoryId)
                .Select(c => BuildCategoryTree(c, allCategories))
                .ToList();

            return category;
        }




        [HttpGet]
        public async Task<IActionResult> Search(string searchTerm, int? page)
        {
            int pageSize = 12;
            int pageNumber = page ?? 1;

            var products = _dataContext.Products
                .Include(p => p.ProductImages)
                .Where(p =>
                    EF.Functions.Collate(p.Name, "SQL_Latin1_General_CP1_CI_AI").Contains(searchTerm) ||
                    EF.Functions.Collate(p.Description, "SQL_Latin1_General_CP1_CI_AI").Contains(searchTerm)
                )
                .Where(p => p.Stock > 0);

            ViewBag.Keyword = searchTerm;

            var pagedList = products.ToPagedList(pageNumber, pageSize);

            return View(pagedList);
        }





        // ProductController.cs
        public async Task<IActionResult> Details(int id)
        {
            var product = await _dataContext.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            // Lấy danh sách review của sản phẩm
            var reviews = await _dataContext.Reviews
                .Where(r => r.ProductId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            // ✅ Tách list Review và Question
            var reviewList = reviews.Where(r => r.Type == ReviewType.Review).ToList();
            var questionList = reviews.Where(r => r.Type == ReviewType.Question).ToList();

            // ✅ Truyền qua ViewBag
            ViewBag.ReviewList = reviewList;
            ViewBag.QuestionList = questionList;
            ViewBag.ReviewCount = reviewList.Count;
            ViewBag.QuestionCount = questionList.Count;

            //// ✅ Tính rating chỉ dựa trên Review
            //double averageRating = reviewList.Any() ? reviewList.Where(r => r.Rating.HasValue).Average(r => r.Rating.Value) : 0;
            //ViewBag.AverageRating = averageRating;

            // Tính trung bình rating
            double averageRating = reviews.Any() ? reviews.Where(r => r.Rating.HasValue).Average(r => r.Rating.Value) : 0;

            ViewBag.Reviews = reviews;                 // Gửi list review cho view
            ViewBag.AverageRating = averageRating;     // Gửi rating trung bình
            ViewBag.ReviewCount = reviews.Count;       // Tổng số review

            // ✅ Tách riêng số lượng
            ViewBag.ReviewCount = reviews.Count(r => r.Type == ReviewType.Review);
            ViewBag.QuestionCount = reviews.Count(r => r.Type == ReviewType.Question);

            // Tổng số review/question
            int totalReviews = reviews.Count(r => r.Type == ReviewType.Review);

            // Số lượng review cho từng mức sao (1..5)
            var starCounts = new int[6]; // index 1..5
            foreach (var r in reviews)
            {
                if (r.Rating.HasValue)
                {
                    starCounts[r.Rating.Value]++;
                }
            }

            // Truyền dữ liệu qua ViewBag
            ViewBag.Reviews = reviews;
            ViewBag.AverageRating = averageRating;
            ViewBag.ReviewCount = totalReviews;
            ViewBag.StarCounts = starCounts;
            ViewBag.TotalReviews = totalReviews;

            // ✅ Lấy sản phẩm liên quan
            var relatedProducts = await _dataContext.Products
                .Include(p => p.ProductImages)
                .Where(p => p.CategoryId == product.CategoryId && p.ProductId != id)
                .Take(4)
                .ToListAsync();
            ViewBag.RelatedProducts = relatedProducts;

            var viewModel = new ProductReviewModel
            {
                ProductId = product.ProductId,
                ProductModel = product
            };

            return View(viewModel);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CommentProduct(ProductReviewModel model)
        {
            var product = await _dataContext.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.ProductId == model.ProductId);

            if (product == null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.ProductModel = product;

                ViewBag.Reviews = await _dataContext.Reviews
                    .Where(r => r.ProductId == product.ProductId)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();

                return View("Details", model);
            }

            var review = new Review
            {
                ProductId = product.ProductId,
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Rating = model.Type == ReviewType.Review ? model.Rating : null, // nếu là câu hỏi thì không cần rating
                Title = model.Title,
                Content = model.Content,
                VideoUrl = model.VideoUrl,
                ImagePaths = model.ImagePaths,
                Type = model.Type, // ⭐ quan trọng
                CreatedAt = DateTime.Now
            };

            _dataContext.Reviews.Add(review);
            await _dataContext.SaveChangesAsync();

            TempData["success"] = model.Type == ReviewType.Review
                ? "Đánh giá đã được gửi."
                : "Câu hỏi đã được gửi.";

            return RedirectToAction("Details", new { id = product.ProductId });
        }








    }






}

