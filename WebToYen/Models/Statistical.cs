using System.ComponentModel.DataAnnotations;

namespace WebToYen.Models
{
    public class Statistical
    {
        [Key]
        public int Id { get; set; }
        // Tổng quan
        public int TotalProducts { get; set; }    // Tổng số sản phẩm
        public int TotalOrders { get; set; }      // Tổng số đơn hàng
        public int TotalUsers { get; set; }       // Tổng số khách hàng
        public int TotalCategories { get; set; }  // Tổng số danh mục

        // Thống kê bán hàng
        public int TotalQuantity { get; set; }
        public int TotalProductsSold { get; set; }   // Tổng số lượng sản phẩm đã bán
        public decimal TotalRevenue { get; set; }    // Doanh thu
        public decimal TotalProfit { get; set; }     // Lợi nhuận (Revenue - Chi phí)

        // Thống kê theo ngày / tháng
        public int OrdersToday { get; set; }
        public int OrdersThisMonth { get; set; }
        public DateTime DateCreate { get; set; }
    }
}
