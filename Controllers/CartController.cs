using Microsoft.AspNetCore.Mvc;
//using MyFancyCV.Extensions;
using System.Collections.Generic;
using System.Linq;


    [Route("cart")]
    public class CartController : Controller
    {
        private const string CartSessionKey = "CartItems";

        [HttpGet]
        [Route("")]
        public IActionResult Index()
        {
            var cartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            return View(cartItems);
        }

        [HttpPost]
        [Route("update/{productId}")]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var cartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();

            var item = cartItems.Find(c => c.ProductId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                HttpContext.Session.SetObjectAsJson(CartSessionKey, cartItems);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Route("remove/{productId}")]
        public IActionResult RemoveFromCart(int productId)
        {
            var cartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();

            var item = cartItems.Find(c => c.ProductId == productId);
            if (item != null)
            {
                cartItems.Remove(item);
                HttpContext.Session.SetObjectAsJson(CartSessionKey, cartItems);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Route("clear")]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
            return RedirectToAction("Index");
        }
    }

