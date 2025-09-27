using System.ComponentModel.DataAnnotations;

namespace WebToYen.Models
{
    public class CustomerReview
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
