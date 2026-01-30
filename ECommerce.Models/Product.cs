using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is requiered")]
        [MaxLength(100, ErrorMessage = "Name can't be longer than 100 characters")]
        [Display(Name = "Product Name")]
        public string Name { get; set; }
        [Display(Name = "Description of product")]
        public string Description { get; set; }
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; }
        
        [Required(ErrorMessage = "Price is requiered")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        [Display(Name = "Product Price")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Stock Quantity is requiered")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock Quantity cannot be negative")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }
        [Required]
        [Display(Name= "Created at")]
        public DateTime CreatedDateTime { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Category id is requiered")]
        [Display(Name = "Category ID")]
        public int CategoryId { get; set; }
        [Display(Name = "Product Category")]
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        public long PriceToCents()
        {
            return (long)(Price * 100);
        }
    }
}
