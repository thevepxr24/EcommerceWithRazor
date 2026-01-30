using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Models
{
    public enum OrderState
    {
        Created,
        Failed,
        FailedToCreate,
        PendintPaid,
        PaidSended,
        RejectPaid,
        Sended,
        Completed,
        Canceled,
        Refunded,
        Deleted,
    }
    public class Order
    {
        [Key]
        public int Id { get; set; }
        [Display(Name ="UserId")]
        public string ApplicationUserId { get; set; }
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }
        [Required]
        [Display(Name ="User name")]
        public string UserName { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:c}")]
        [Display(Name ="Total order")]
        public double TotalOrder {  get; set; }
        public string? SessionId { get; set; }
        public string? PaymentIntentId { get; set; }
        [MaxLength(15, ErrorMessage = "Phone number can't be longer than 15 characters")]
        [Display(Name ="Phone number")]
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        [Display(Name = "Additional instructions")]
        public string AddicionalInstructions { get; set; }
        [Display(Name = "Creation date")]
        public DateTime CreationDate { get; set; } = DateTime.Now;
        [Display(Name = "Order state (Status)")]
        public OrderState? State { get; set; } = OrderState.Created;
    }
}
