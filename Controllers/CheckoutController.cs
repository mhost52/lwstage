using Microsoft.AspNetCore.Mvc;
//using MyFancyCV.Extensions;
using System.Collections.Generic;
using System.Linq;


    public class CheckoutController : Controller
    {
        private const string CartSessionKey = "CartItems";

        [HttpGet]
        public IActionResult Index()
        {
            var cartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var order = new Order
            {
                Items = cartItems,
                TotalAmount = cartItems.Sum(item => item.Price * item.Quantity)
            };
            return View(order);
        }

        [HttpPost]
        public IActionResult Submit(Order order)
        {
            // Recalculate the total amount based on updated quantities
            order.TotalAmount = order.Items.Sum(item => item.Price * item.Quantity);

            // For simplicity, we'll just clear the cart and display a confirmation message
            var totalAmount = order.TotalAmount;

            HttpContext.Session.Remove(CartSessionKey);

            // Pass the total amount to the confirmation view
            return RedirectToAction("Confirmation", new { totalAmount = totalAmount });
        }

        [HttpGet]
        public IActionResult Confirmation(decimal totalAmount)
        {
            ViewBag.TotalAmount = totalAmount;
            return View();
        }
    }

