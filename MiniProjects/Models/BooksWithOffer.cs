namespace MiniProjects.Models
{
    public class BooksWithOffer
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public int Discount { get; set; }
        public ICollection<ProductImage> ProductImages { get; set; }
    }
}
