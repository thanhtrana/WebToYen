using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebToYen.Models.ViewModel
{
    public class ProductReviewModel
    {


        public int ProductId { get; set; }
        public Product ProductModel { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string Phone { get; set; }
        [Range(1, 5, ErrorMessage = "Đánh giá sao từ 1 đến 5")]
        public int? Rating { get; set; }
        public string Title { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        public string Content { get; set; }

        [Url(ErrorMessage = "URL không hợp lệ")]
        public string VideoUrl { get; set; }

        // Lưu danh sách đường dẫn ảnh
        public List<string> ImagePaths { get; set; } = new List<string>();
        public ReviewType Type { get; set; } = ReviewType.Review;


    }
}
