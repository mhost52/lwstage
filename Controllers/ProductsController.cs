using Microsoft.AspNetCore.Mvc;
using MyFancyCV.Services;
using MyFancyCV.Services;
using System.Collections.Generic;


    public class ProductsController : Controller
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var products = _productService.GetProducts();
            return View(products);
        }

        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            var product = _productService.GetProducts().Find(p => p.Id == id);
            if (product != null)
            {
                var cartItem = new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1
                };

                var cartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>("CartItems") ?? new List<CartItem>();

                var existingItem = cartItems.Find(item => item.ProductId == cartItem.ProductId);
                if (existingItem == null)
                {
                    cartItems.Add(cartItem);
                }
                else
                {
                    existingItem.Quantity += cartItem.Quantity;
                }

                HttpContext.Session.SetObjectAsJson("CartItems", cartItems);
            }

            return RedirectToAction("Index", "Cart");
        }
    }

