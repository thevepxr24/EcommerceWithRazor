using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Models
{
    public class ApplicationUser:IdentityUser
    {
        [Required(ErrorMessage = "Your name is requiered")]
        [StringLength(100, ErrorMessage = "Max length is 100")]
        public string names {  get; set; }
        [Required(ErrorMessage = "Your lastname is requiered")]
        [StringLength(150, ErrorMessage = "Max length is 150")]
        public string lastname { get; set; }

        [Required(ErrorMessage = "Your country is requiered")]
        [StringLength(150, ErrorMessage = "Max length is 150")]
        public string country { get; set; }
        [Required(ErrorMessage = "Your state is requiered")]
        [StringLength(300, ErrorMessage = "Max length is 300")]
        public string state { get; set; }
        [Required(ErrorMessage = "Your city is requiered")]
        [StringLength(300, ErrorMessage = "Max length is 300")]
        public string city { get; set; }

        public string address { get; set; }

        [Required(ErrorMessage = "Your zipcode is requiered")]
        [StringLength(10, ErrorMessage = "Max length is 10")]
        public string zipcode { get; set; }
    }
}
