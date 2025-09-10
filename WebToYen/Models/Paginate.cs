using System;

namespace WebToYen.Models
{
    public class Paginate
    {
        public int TotalItems { get; private set; }   // Tổng số item
        public int PageSize { get; private set; }     // Số item mỗi trang
        public int CurrentPage { get; private set; }  // Trang hiện tại
        public int TotalPages { get; private set; }   // Tổng số trang
        public int StartPage { get; private set; }    // Trang bắt đầu hiển thị
        public int EndPage { get; private set; }      // Trang kết thúc hiển thị

        public Paginate() { }

        // Constructor khởi tạo phân trang
        public Paginate(int totalItems, int page, int pageSize = 10)
        {
            // Tính tổng số trang (làm tròn lên)
            int totalPages = (int)Math.Ceiling((decimal)totalItems / pageSize);
            int currentPage = page;

            // Xác định phạm vi trang hiển thị (ví dụ: hiển thị 10 trang từ 1-10, 2-11, ...)
            int startPage = currentPage - 5;
            int endPage = currentPage + 4;

            // Nếu startPage nhỏ hơn hoặc bằng 0 thì điều chỉnh lại
            if (startPage <= 0)
            {
                endPage += (1 - startPage); // Dịch endPage để bù lại
                startPage = 1;
            }

            // Nếu endPage vượt quá tổng số trang thì điều chỉnh lại
            if (endPage > totalPages)
            {
                endPage = totalPages;

                if (endPage > 10)
                {
                    startPage = endPage - 9;
                }
            }

            // Gán giá trị cho các thuộc tính
            TotalItems = totalItems;
            CurrentPage = currentPage;
            PageSize = pageSize;
            TotalPages = totalPages;
            StartPage = startPage;
            EndPage = endPage;
        }
    }
}
