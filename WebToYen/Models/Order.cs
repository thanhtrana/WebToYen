using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebToYen.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public string UserId { get; set; }
        public string OrderCode { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        // Thông tin liên hệ
        public string FullName { get; set; }
        public string UserEmail { get; set; }
        public string Phone { get; set; }

        // Địa chỉ giao hàng
        public string City { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
        public string StreetAddress { get; set; }

        //public int Status { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingFee { get; set; }
        public string CouponCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountAmount { get; set; } // Số tiền giảm giá


        public string PaymentMethod { get; set; }
        public string ShippingAddress { get; set; }
        public DateTime? PaidAt { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<MomoInfo> MomoInfos { get; set; } = new List<MomoInfo>();
        public ICollection<VnpayInfo> VnpayInfos { get; set; } = new List<VnpayInfo>();


    }
}
