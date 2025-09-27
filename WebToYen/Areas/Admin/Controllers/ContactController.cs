using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
        [Area("Admin")]
        [Authorize(Roles = "Manager,Admin")]
        [Route("Admin/[controller]/[action]")]

    public class ContactController : Controller
    {

        private readonly DataContext _dataContext;
        private readonly IWebHostEnvironment _environment;
        public ContactController(DataContext context, IWebHostEnvironment environment)
        {
            _dataContext = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var contact = _dataContext.Contacts.ToList();
            return View(contact);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string keyword, int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var query = _dataContext.Contacts.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.Trim().ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(keyword) ||
                    c.Email.ToLower().Contains(keyword) ||
                    c.Phone.Contains(keyword) ||
                    (!string.IsNullOrEmpty(c.Description) && c.Description.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(c.ContactType) && c.ContactType.ToLower().Contains(keyword))
                );
            }

            int totalItems = await query.CountAsync();
            int recSkip = (page - 1) * pageSize;

            var data = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip(recSkip)
                .Take(pageSize)
                .ToListAsync();

            var pager = new Paginate(totalItems, page, pageSize);
            ViewBag.Pager = pager;
            ViewBag.Keyword = keyword;

            if (!data.Any())
            {
                TempData["warning"] = "Không tìm thấy kết quả nào phù hợp với từ khóa.";
            }

            return View(data); // => Search.cshtml
        }





        //[Route("Edit")]
        public async Task<IActionResult> Edit(int Id)
        {
            Contact contact = await _dataContext.Contacts.FindAsync(Id);


            return View(contact);

        }


        // GET: Admin/Contact/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Contact/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact)
        {
            if (ModelState.IsValid)
            {
                contact.CreatedAt = DateTime.Now;
                _dataContext.Add(contact);
                await _dataContext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            TempData["error"] = "Tạo mới liên hệ thất bại!";
            return View(contact);
        }




        //[Route("Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contact contact)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại.";
                return View(contact);
            }

            var existingContact = await _dataContext.Contacts.FindAsync(id);
            if (existingContact == null)
            {
                return NotFound();
            }

            // Cập nhật thông tin
            existingContact.Name = contact.Name;
            existingContact.Email = contact.Email;
            existingContact.Phone = contact.Phone;
            existingContact.Description = contact.Description;
            existingContact.ContactType = contact.ContactType;
            existingContact.CreatedAt = contact.CreatedAt;

            // CẬP NHẬT TRẠNG THÁI ĐÃ XỬ LÝ
            existingContact.IsHandled = contact.IsHandled;

            try
            {
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Cập nhật liên hệ thành công!";
            }
            catch (Exception ex)
            {
                TempData["error"] = "Có lỗi khi lưu: " + ex.Message;
                return View(contact);
            }

            return RedirectToAction("Index");
        }




        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _dataContext.Contacts.FirstOrDefaultAsync(p => p.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            _dataContext.Contacts.Remove(contact);
            await _dataContext.SaveChangesAsync();

            TempData["success"] = "Liên hệ đã được xóa.";
            return RedirectToAction("Index");
        }



    }
}
