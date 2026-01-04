using System.ComponentModel.DataAnnotations;

namespace MiniProjects.Models
{
    public class Product : BaseEntity
    {

        [Required]
        [MaxLength(60)]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Author { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<ProductImage> ProductImages { get; set; }
        

    }
}
