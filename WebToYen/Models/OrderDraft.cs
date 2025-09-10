using System.ComponentModel.DataAnnotations;

namespace WebToYen.Models
{
    public class OrderDraft
    {
        [Key]
        public int OrderDraftId { get; set; }

        public string UserId { get; set; }
        public string UserEmail { get; set; }

        public string FullName { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
        public string StreetAddress { get; set; }
        public string ShippingAddress { get; set; }

        public decimal ShippingFee { get; set; }
        public string CouponCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public string OrderCode { get; set; }  // Dùng khi chuyển thành Order
        public string Status { get; set; }     // Pending, Paid, Failed, Cancelled, etc
        public DateTime? OrderDate { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<OrderDraftItem> OrderDraftItems { get; set; }
    }
}
