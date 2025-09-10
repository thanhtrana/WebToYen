using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebToYen.Models
{
    public class OrderDraftItem
    {
        [Key]
        public int OrderDraftItemId { get; set; }

        public int OrderDraftId { get; set; }
        [ForeignKey("OrderDraftId")]
        public OrderDraft OrderDraft { get; set; }

        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public string OrderCode { get; set; }  // Sau này khi chuyển sang Order có thể dùng

        // ✅ Navigation property cho Product
        [ForeignKey("ProductId")]
        public Product Product { get; set; }
    }
}
