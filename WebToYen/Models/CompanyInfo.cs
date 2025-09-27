using System.Security.Cryptography.X509Certificates;

namespace WebToYen.Models
{
    public class CompanyInfo
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string TaxCode { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Logo { get; set; }
        public string LogoBCT { get; set; }

        // 1 công ty có nhiều cửa hàng
        public ICollection<StoreLocation> Stores { get; set; }
    }
}
