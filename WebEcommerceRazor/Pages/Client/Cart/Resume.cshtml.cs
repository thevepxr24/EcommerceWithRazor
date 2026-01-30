using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stripe.Checkout;
using Stripe.Climate;
using System.Diagnostics;
using System.Security.Claims;
using Order = ECommerce.Models.Order;

namespace WebEcommerceRazor.Pages.Client.Cart
{
    [Authorize(Roles = CNT.Admin + "," + CNT.Client)]
    public class ResumeModel : PageModel
    {
        readonly IUnitOfWork _unitOfWork;
        [BindProperty]
        public Order Order { get; set; }
        public IEnumerable<ShoppyCart> ListShoppyCart { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        //public decimal TotalOrder { get; set; }

        public ResumeModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            Order = new Order();
        }
        public IActionResult OnGet()
        {
            ClaimsIdentity claimsIdentity = (ClaimsIdentity)User.Identity;
            Claim claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if(claim == null)
            {
                return NotFound();
            }
            ApplicationUser = _unitOfWork.ApplicationUser.GetFirstOrDefault(
                u => u.Id == claim.Value);
            if (ApplicationUser == null) {
                return NotFound();
            }
            //User info
            Order.UserName = $"{ApplicationUser.names} {ApplicationUser.lastname}";
            Order.PhoneNumber = $"{ApplicationUser.PhoneNumber}";
            Order.Address = $"{ApplicationUser.address}";
            Order.TotalOrder = 0 ;
            
            //List of items buyed
            ListShoppyCart = _unitOfWork.ShoppyCart.GetAll(
             filter: lsc => lsc.ApplicationUserId == ApplicationUser.Id,
             "Product, Product.Category");
            foreach (ShoppyCart item in ListShoppyCart)
            {
                Order.TotalOrder += Convert.ToDouble(item.Amount * item.Product.Price);
            }
            return Page();
        }

        public IActionResult OnPost() {
            ClaimsIdentity claimsIdentity = (ClaimsIdentity)User.Identity;
            Claim claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null)
            {
                TempData["Error"] = "Fail user identity...";
                return NotFound();
            }
            ApplicationUser = _unitOfWork.ApplicationUser.GetFirstOrDefault(
                u => u.Id == claim.Value);
            if (ApplicationUser == null)
            {
                TempData["Error"] = "Fail user data...";
                return NotFound();
            }
            //List of items buyed
            IEnumerable<ShoppyCart> ListShoppyCart = _unitOfWork.ShoppyCart.GetAll(
             filter: lsc => lsc.ApplicationUserId == ApplicationUser.Id,
             "Product, Product.Category");
            if (ListShoppyCart.Count() <= 0)
            {
                TempData["Error"] = "No items was added...";
                return NotFound();
            }
            decimal total = 0;
            foreach (ShoppyCart item in ListShoppyCart)
            {
                total += (item.Amount * item.Product.Price);
            }
            Order createOrder = new Order() { 
                State = OrderState.Created,
                CreationDate = DateTime.Now,
                ApplicationUserId = ApplicationUser.Id,
                UserName = Order.UserName,
                TotalOrder = Convert.ToDouble(total),
                PhoneNumber = Order.PhoneNumber,
                Address = Order.Address,
                AddicionalInstructions = Order.AddicionalInstructions,
            };
            _unitOfWork.Order.Add(createOrder);
            _unitOfWork.Save();
            this.Order = createOrder;
            //Add order details
            total = 0;
            foreach (ShoppyCart item in ListShoppyCart)
            {
                OrderDetails od = new OrderDetails
                {
                    OrderId = createOrder.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    ProductAmount = item.Amount,
                    ProductPrice = item.Product.Price,
                };
                _unitOfWork.OrderDetails.Add(od);
                _unitOfWork.Save();
            }
            //_unitOfWork.ShoppyCart.RemoveRange(ListShoppyCart);
            //_unitOfWork.Save();

            //Stripe payment process could be added here
            var domain = $"{Request.Scheme}://{Request.Host.Value}";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"{domain}/Client/Cart/OrderConfirm?id={Order.Id}",
                CancelUrl = $"{domain}/Client/Cart/Index",
            };

            //Add Items
            foreach (var item in ListShoppyCart)
            {
                var sessionLineItem = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = item.Product.PriceToCents(),
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Product.Name,
                            Description = item.Product.Description,
                        },
                    },
                    Quantity = item.Amount,
                };
                options.LineItems.Add(sessionLineItem);
            }

            var service = new SessionService();
            Session session = service.Create(options);
            Response.Headers.Add("Location", session.Url);

            Order.SessionId = session.Id;
            _unitOfWork.Order.Update(Order);
            TempData["Success"] = "Orden enviada...";
            return new StatusCodeResult(303);
        }
    }
}
