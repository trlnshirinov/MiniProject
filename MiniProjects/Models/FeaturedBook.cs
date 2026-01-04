namespace MiniProjects.Models
{
    public class FeaturedBook : BaseEntity
    {
        public string Image { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Price { get; set; }
        public bool IsFeatured { get; set; }
    }
}
