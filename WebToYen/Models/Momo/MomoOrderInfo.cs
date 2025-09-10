namespace WebToYen.Models.Momo
{
    public class MomoOrderInfo
    {
        public string FullName { get; set; }      // tên KH (nếu cần)
        public string OrderId { get; set; }       // mã đơn gửi sang MoMo
        public string OrderInfo { get; set; }     // mô tả đơn hàng
        public long Amount { get; set; }          // số tiền
        public string ReturnUrl { get; set; }     // callback sau khi thanh toán
        public string NotifyUrl { get; set; }
    }
}
