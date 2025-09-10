using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebToYen.Models.ViewModel;

namespace WebToYen.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string Phone { get; set; }

        // Đánh giá sao (1 đến 5) - optional với câu hỏi
        [Range(1, 5, ErrorMessage = "Đánh giá sao từ 1 đến 5")]
        public int? Rating { get; set; }

        public string Title { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        public string Content { get; set; }

        [Url(ErrorMessage = "URL không hợp lệ")]
        public string VideoUrl { get; set; }

        // Lưu danh sách đường dẫn ảnh
        public List<string> ImagePaths { get; set; } = new List<string>();

        // Kiểu dữ liệu: đánh giá hay câu hỏi
        public ReviewType Type { get; set; } = ReviewType.Review;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
    public enum ReviewType
    {
        Review,   // Đánh giá sản phẩm
        Question  // Câu hỏi về sản phẩm
    }
}
