using System.ComponentModel.DataAnnotations;

namespace ProductAPIDemo.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required]
        [MaxLength(150)]
        public string SupplierName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string SupplierAddress { get; set; } = string.Empty;

        [MaxLength(50)]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        // One supplier can supply multiple products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
