using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyEShop.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyEShop.Data;

namespace MyEShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MyEshopContext _context;
        private static Cart _cart = new Cart();
        public HomeController(ILogger<HomeController> logger, MyEshopContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var item = _context.Products.ToList();
            return View(item);
        }

    
        public IActionResult Detail(int id)
        {
            var product = _context.Products
                .Include(i => i.Item)
                .SingleOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            var categories = _context.Products
                .SelectMany(c => c.CategoryToProducts)
                .Select(ca => ca.Category)
                .Distinct()
                .ToList();
            var vm = new DetailViewModel()
            {
                Product = product,
                Categories = categories
            };
            return View(vm);
        }

        public IActionResult AddToCart(int itemId)
        {
            var product = _context.Products
                .Include(i => i.Item)
                .SingleOrDefault(p => p.ItemId == itemId);
            if (product != null)
            {
                var cartItem = new CartItem()
                {
                    Item = product.Item,
                    Quantity = 1
                };
                _cart.addItem(cartItem);
            }
            return RedirectToAction("ShowCart");
        }

        public IActionResult ShowCart()
        {
            var cartVM = new CartViewModel()
            {
                CartItems = _cart.CartItems,
                OrderTotal = _cart.CartItems.Sum(c=> c.getTotalPrice())
            };
            return View(cartVM);
        }

        public IActionResult RemoveCart(int itemId)
        {
            _cart.removeItem(itemId);

            return RedirectToAction("ShowCart");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
