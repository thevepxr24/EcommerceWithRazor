using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stripe.Checkout;

namespace WebEcommerceRazor.Pages.Client.Cart
{
    [Authorize(Roles = CNT.Admin + "," + CNT.Client)]
    public class OrderConfirmModel : PageModel
    {
        readonly IUnitOfWork _unitOfWork;
        public int OrderId { get; set; }
        public string PaymentIntentId { get; set; }
        public OrderConfirmModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void OnGet(int id)
        {
            OrderId = id;
            Order order = _unitOfWork.Order.GetFirstOrDefault(o => o.Id == id);

            if (order.SessionId != null)
            {
                SessionService service = new SessionService();
                Session session = service.Get(order.SessionId);
                if (session.PaymentStatus.ToLower() == "paid")
                {
                    order.PaymentIntentId = session.PaymentIntentId;
                    order.State = OrderState.PaidSended;
                    _unitOfWork.Save();
                }
            }

            List<ShoppyCart> ShoppyCart = _unitOfWork.ShoppyCart.GetAll(
                u => u.ApplicationUserId == order.ApplicationUserId
                ).ToList();

            _unitOfWork.ShoppyCart.RemoveRange(ShoppyCart);
            _unitOfWork.Save();
        }
    }
}
