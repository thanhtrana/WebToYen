using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebToYen.Models
{
    public class ProductQuantity
    {
        [Key]
        public int QuantityId { get; set; }
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải từ 0 trở lên")]
        public int Quantity { get; set; }

        public DateTime DateTime { get; set; } = DateTime.Now;


        // Tuỳ chọn: thêm Product navigation để lấy thông tin sản phẩm nếu cần
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}
