using System.ComponentModel.DataAnnotations;

namespace WebToYen.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Họ và Tên")]
        [Display(Name = "Họ và Tên")]
        [MaxLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Địa chỉ Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Nội dung liên hệ")]
        [Display(Name = "Nội dung liên hệ")]
        [DataType(DataType.MultilineText)]
        [MaxLength(1000, ErrorMessage = "Nội dung không được vượt quá 1000 ký tự")]
        public string Description { get; set; }

        [Display(Name = "Bản đồ (Google Map)")]
        public string Map { get; set; }
        [Display(Name = "Ngày gửi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Display(Name = "Loại liên hệ")]
        public string ContactType { get; set; }

        [Display(Name = "Đã xử lý")]
        public bool IsHandled { get; set; } = false;


    }
}
