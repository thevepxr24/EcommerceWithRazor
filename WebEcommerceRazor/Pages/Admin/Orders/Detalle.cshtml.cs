using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebEcommerceRazor.Pages.Admin.Orders
{
    [Authorize(Roles = CNT.Admin)]
    public class DetalleModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;
        [BindProperty(SupportsGet = true)]
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public IEnumerable<OrderDetails> OrderDetailsList { get; set; }

        public List<OrderState> StateList { get; set; } = new List<OrderState>() { 
            OrderState.Completed,
            OrderState.Canceled,
            OrderState.Refunded
        };
        public DetalleModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult OnGet(int OrderId)
        {
            Order = _unitOfWork.Order.GetFirstOrDefault(o => o.Id == OrderId, "ApplicationUser");
            if(Order == null)
            {
                return NotFound("Orden no encontrada");
            }
            OrderDetailsList = _unitOfWork.OrderDetails.GetAll(u => u.OrderId == OrderId, "Product");
            return Page();
        }

        public IActionResult OnPostUpdateState(int id, int newState)
        {
            //Get order by id
            Order order = _unitOfWork.Order.GetFirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                return new JsonResult(new { success = false, message = "Orden no encontrada." });
            }

            //Validation order state
            if (order.State == OrderState.Refunded || order.State == OrderState.Completed || order.State == OrderState.Canceled)
            {
                //Error cannot change state
                return new JsonResult(new { success = false, message = "Estado inválido." });
            }

            //Update order state
            order.State = (OrderState)newState;
            _unitOfWork.Save();

            return new JsonResult(new { success = true, message = "El estado de la orden se actualizó correctamente." });
        }
    }
}
