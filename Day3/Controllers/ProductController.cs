using System;
using Day3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bai3.Controllers
{
    public class ProductController : Controller
    {
        //Gia lap "co so du lieu trong bo nho"//
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1500, Description = "Powerful laptop"},
            new Product { Id = 2, Name = "Mouse", Price = 25, Description = "Wireless mouse"},
            new Product { Id = 3, Name = "Keyboard", Price = 45, Description = "Mechanical keyboard"}
        };
        // Giới hạn số lượng sản phẩm tối đa
        private const int MaxProducts = 100;
        public IActionResult Index()
        {
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            // Kiểm tra giới hạn số lượng
            if (products.Count >= MaxProducts)
            {
                ModelState.AddModelError(string.Empty, $"Đã đạt số lượng sản phẩm tối đa ({MaxProducts}).");
                return View(product);
            }

            // Kiểm tra trùng tên (không phân biệt hoa/thường)
            if (products.Any(p => string.Equals(p.Name, product.Name, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(product.Name), "Tên sản phẩm đã tồn tại.");
                return View(product);
            }

            // Sinh Id tự động để người dùng không phải nhập tay
            product.Id = products.Any() ? products.Max(p => p.Id) + 1 : 1;
            products.Add(product);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            // Kiểm tra trùng tên (ngoại trừ chính sản phẩm đang sửa)
            if (products.Any(p => p.Id != product.Id && string.Equals(p.Name, product.Name, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(product.Name), "Tên sản phẩm đã tồn tại.");
                return View(product);
            }

            var existingProduct = products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct == null)
            {
                return NotFound();
            }
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Description = product.Description;
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            products.Remove(product);
            return RedirectToAction(nameof(Index));


        }
    }
}
