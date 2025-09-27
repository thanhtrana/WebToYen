using System.ComponentModel.DataAnnotations.Schema;

namespace WebToYen.Models
{
    public class ArticleBlock
    {
        public int Id { get; set; }

        public int ArticleId { get; set; } // Foreign Key
        public string Paragraph { get; set; }
        public string ImageUrl { get; set; }
        public string Caption { get; set; }

        // Không map vào DB, chỉ để nhận file upload
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        // Navigation property
        public virtual Article Article { get; set; }
    }
}
