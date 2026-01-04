namespace MiniProjects.Models
{
    public class BestSelling : BaseEntity
    {
        public string Image { get; set; }
        public string Author { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
    }
}
