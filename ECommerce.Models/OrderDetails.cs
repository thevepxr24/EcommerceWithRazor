using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Models
{
    public class OrderDetails
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
        [Required]
        [Display(Name = "Name of product")]
        public string ProductName { get; set; }
        [Required]
        [Display(Name = "Product amount when order request")]
        [Range(1, int.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public int ProductAmount { get; set; }
        [Required]
        [Display(Name = "Product price when order request")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal ProductPrice { get; set; }
    }
}
