namespace WebToYen.Models
{
    public class FooterLink
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public int Order { get; set; } // thứ tự hiển thị
        public string Group { get; set; }    // Nhóm link: "Hướng dẫn", "Chính sách", "Liên hệ"
    }
}
