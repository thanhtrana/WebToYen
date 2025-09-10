namespace WebToYen.Models
{
    public class OrderInfo
    {
        public string FullName { get; set; }
        public string OrderId { get; set; }
        public string OrderDescription { get; set; }  // sửa tên cho đúng
        public long Amount { get; set; }

        // Thêm để dùng cho MoMo
        public string ReturnUrl { get; set; }
        public string NotifyUrl { get; set; }
    }
}
