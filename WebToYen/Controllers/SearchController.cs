using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;
using System.Collections.Generic;
using System.Linq;

public class SearchController : Controller
{
    private readonly DataContext _context;

    public SearchController(DataContext context)
    {
        _context = context;
    }

    // GET: /Search?query=...
    public IActionResult Index(string query)
    {
        ViewBag.Query = query;

        if (string.IsNullOrWhiteSpace(query))
        {
            ViewBag.Message = "Vui lòng nhập từ khóa để tìm kiếm.";
            return View(new List<Product>());
        }

        var results = _context.Products
                              .Include(p => p.ProductImages)
                              .Where(p =>
                                  EF.Functions.Collate(p.Name, "SQL_Latin1_General_CP1_CI_AI").Contains(query) ||
                                  EF.Functions.Collate(p.ShortDescription, "SQL_Latin1_General_CP1_CI_AI").Contains(query) ||
                                  EF.Functions.Collate(p.Description, "SQL_Latin1_General_CP1_CI_AI").Contains(query)
                              )
                              .OrderBy(p => p.Name)
                              .ToList();

        if (!results.Any())
        {
            ViewBag.Message = $"Không tìm thấy kết quả cho '{query}'. Vui lòng thử lại!";
        }

        return View(results);
    }

}
