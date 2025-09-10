using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebToYen.Models
{
    public enum DiscountType
    {
        Percent = 1,  // Giảm theo %
        Amount = 2    // Giảm theo số tiền
    }

    public class Promotion
    {
        [Key]
        public int PromotionId { get; set; }

        [Required(ErrorMessage = "Tên khuyến mãi là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Tiêu đề là bắt buộc")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Mã giảm giá là bắt buộc")]
        [StringLength(50, ErrorMessage = "Mã giảm giá không được vượt quá 50 ký tự")]
        public string Code { get; set; }

        public string Description { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Trạng thái là bắt buộc")]
        public int Status { get; set; }

        [Required(ErrorMessage = "Loại giảm giá là bắt buộc")]
        public DiscountType DiscountType { get; set; }   // Percent hoặc Amount

        [Required(ErrorMessage = "Giá trị giảm giá là bắt buộc")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá trị giảm giá phải lớn hơn 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }       // Nếu Percent thì = %, nếu Amount thì = số tiền

        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Ngày kết thúc là bắt buộc")]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<ProductPromotion> ProductPromotions { get; set; } = new List<ProductPromotion>();
    }

}
