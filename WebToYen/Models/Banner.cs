using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebToYen.Models
{
    public class Banner
    {
        [Key]
        public int BannerId { get; set; }
        public string BannerName { get; set; }
        [StringLength(100)]
        public string Image { get; set; }
        [StringLength(100)]
        public string LinkTo { get; set; }
        [StringLength(100)]
        public string Title { get; set; }
        public int? Status { get; set; }
        public string Position { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; } = 0;
        [NotMapped]
        [FileExtensions]
        public IFormFile ImageUpload { get; set; }
    }
}
