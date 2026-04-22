using System.ComponentModel.DataAnnotations;

namespace ProductAPIDemo.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        public string CategoryDescription { get; set; } = string.Empty;

        // One category can have multiple products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
