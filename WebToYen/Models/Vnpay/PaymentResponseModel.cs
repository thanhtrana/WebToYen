namespace WebToYen.Models.Vnpay
{
    public class PaymentResponseModel
    {
        public string OrderDescription { get; set; } // Mô tả đơn hàng
        public string TransactionId { get; set; } //Mã giao dịch (giả định là mã từ VNPay hoặc hệ thống)
        public string OrderId { get; set; }
        public string PaymentMethod { get; set; } // phuong thuc thanh toan
        public string PaymentId { get; set; }
        public bool Success { get; set; }
        public string Token { get; set; }
        public string VnPayResponseCode { get; set; }

    }
}
