namespace WebToYen.Models
{
    public class ContactFormModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Description { get; set; }   // Lưu Service hoặc nội dung
        public string ContactType { get; set; }   // "Form tư vấn" hay "Liên hệ thường"
        public string Service { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsHandled { get; set; } = false;
    }
}
