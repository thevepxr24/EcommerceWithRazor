using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is requiered")]
        [StringLength(100, ErrorMessage = "Max 100 characters")]
        [Display(Name = "Category Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Display order is requiered")]
        [Range(1, 100, ErrorMessage = "Input between 1 and 100")]
        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }
        [Required]
        [Display(Name = "Created Date")]
        public DateTime CreatedDateTime { get; set; } = DateTime.Now;
        
        public ICollection<Product> Products { get; set; }
    }
}
