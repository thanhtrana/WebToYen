namespace WebToYen.Models.Vnpay
{
    public class PaymentInformationModel
    {
        public string OrderId { get; set; }         // ✅ Mã đơn hàng (vnp_TxnRef)
        public string OrderType { get; set; }       // ✅ Loại đơn hàng (vnp_OrderType) — ví dụ: "billpayment"
        public long Amount { get; set; }            // ✅ Số tiền cần thanh toán (vnp_Amount) — phải là số nguyên (x100)
        public string OrderDescription { get; set; } // ✅ Mô tả đơn hàng (vnp_OrderInfo)
        public string Name { get; set; }            // ✅ Tên người mua — (optional, dùng cho vnp_Bill_* nếu cần)
        public string BankCode { get; set; }        // ✅ Mã ngân hàng (vnp_BankCode) — optional
        public string Locale { get; set; } = "vn";  // ✅ Locale (vnp_Locale), mặc định là "vn"
        public string ReturnUrl { get; set; }       // ✅ URL redirect về site bạn sau khi thanh toán
        public string IpnUrl { get; set; }

    }
}
