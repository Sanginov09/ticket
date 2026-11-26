using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class UserInfo
    {
        public string Login { get; set; }
        public string Role { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public List<Products> Products { get; set; } = new List<Products>();
        public List<UserInfo> Users { get; set; } = new List<UserInfo>();
    }

    public class AdminController : Controller
    {
        private bool IsAdmin()
        {
            string role = HttpContext.Session.GetString("UserRole");
            return role == "Admin" || role == "Администратор";
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Доступ разрешён только администратору.";
                return RedirectToAction("Login", "Account");
            }

            ProductsRepository.GetProductsAsync();
            var model = new AdminDashboardViewModel
            {
                Products = ProductsRepository.products
            };

            using (var conn = new SqlConnection(ProductsRepository.ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Login, Role FROM Users", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        model.Users.Add(new UserInfo
                        {
                            Login = reader.GetString(0),
                            Role = reader.GetString(1).Trim()
                        });
                    }
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult AddProduct(string name, decimal price, string category)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (!string.IsNullOrWhiteSpace(name) && price > 0)
            {
                ProductsRepository.AddProduct(name, price, category);
                TempData["AdminMessage"] = $"Билет «{name}» добавлен в базу данных.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            ProductsRepository.DeleteProduct(id);
            TempData["AdminMessage"] = "Позиция удалена из базы данных.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ChangeRole(string login, string newRole)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            using (var conn = new SqlConnection(ProductsRepository.ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Users SET Role = @role WHERE Login = @log", conn);
                cmd.Parameters.AddWithValue("@role", newRole);
                cmd.Parameters.AddWithValue("@log", login);
                cmd.ExecuteNonQuery();
            }

            TempData["AdminMessage"] = $"Роль пользователя {login} изменена на {newRole}.";
            return RedirectToAction("Index");
        }
    }
}
