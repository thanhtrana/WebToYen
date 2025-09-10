using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebToYen.Models;
namespace WebToYen.Models
{


    public class MomoInfo
    {
        [Key]
        public int Id { get; set; }

        // Đây là FK tới Order


        // FK tới Order
        public int? OrderRefId { get; set; }   // Cho phép null

        [ForeignKey(nameof(OrderRefId))]
        public virtual Order Order { get; set; }
        public string FullName { get; set; }
        public string MomoOrderId { get; set; }   // 🔹 Lưu mã MoMo 63892212…
        public string TransId { get; set; }       // MoMo transaction id
        public decimal Amount { get; set; }
        public string OrderInfo { get; set; }
        public DateTime DatePaid { get; set; }
    }
}