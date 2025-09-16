using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyEShop.Data;

namespace MyEShop.Controllers
{
    public class ProductController1 : Controller
    {
        private MyEshopContext _context;

        public ProductController1(MyEshopContext context)
        {
            _context = context;
        }

        [Route("Group/{id}/{name}")]
        public IActionResult ShowProductByGroupId(int id, string name)
        {
            ViewData["GroupName"] = name;
            var product = _context.CategoryToProducts
                .Where(c => c.CategoryId == id)
                .Include(c => c.Product)
                .Select(p => p.Product)
                .ToList();
            return View(product);
        }

       
    }
}
