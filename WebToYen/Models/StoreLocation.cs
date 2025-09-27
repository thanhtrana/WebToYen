namespace WebToYen.Models
{
    public class StoreLocation
    {
        public int Id { get; set; }
        public string StoreName { get; set; }   // VD: "Cửa hàng Hà Nội"
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string WorkingHours { get; set; }

        // Quan hệ 1 công ty - nhiều cửa hàng
        public int CompanyInfoId { get; set; }
        public CompanyInfo CompanyInfo { get; set; }

    }
}
