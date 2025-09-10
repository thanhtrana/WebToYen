namespace WebToYen.Models
{
    public class VnpayInfo
    {
        public int Id { get; set; }

        // Khóa ngoại tới đơn hàng
        public int OrderId { get; set; }
        public Order Order { get; set; }

        // Thông tin giao dịch từ VNPay
        public string TransactionId { get; set; }     // Mã giao dịch từ VNPay
        public string PaymentId { get; set; }         // Có thể map với vnp_TxnRef (OrderCode của bạn)
        public string BankCode { get; set; }
        public decimal Amount { get; set; }
        public string VnPayResponseCode { get; set; } // vnp_ResponseCode
        public DateTime DatePaid { get; set; }
    }
}
