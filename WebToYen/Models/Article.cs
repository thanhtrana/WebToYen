namespace WebToYen.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Intro { get; set; }
        public string Author { get; set; }
        public DateTime PublishedAt { get; set; }
        public string Category { get; set; }

        // Navigation property
        public virtual ICollection<ArticleBlock> Blocks { get; set; }
    }
}
