namespace WebToYen.Models
{
    public enum OrderStatus
    {
        Pending = 1,     // Chờ xử lý
        Confirmed = 2,   // Đã xác nhận
        Shipping = 3,    // Đang giao
        Completed = 4,   // Hoàn tất
        Cancelled = 5,   // Người dùng hủy
        Paid = 6,        // Đã thanh toán
        Failed = 7       // Thanh toán thất bại
    }
}
