using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text.Json;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class PurchasedTicket
    {
        public string Code { get; set; }
        public string EventName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string Seat { get; set; }
        public string Buyer { get; set; }
        public string Date { get; set; }
    }

    public class ItemsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Ticket ticket = null;
            string query = "SELECT Id, Name, Price, Category FROM Products WHERE Id = @id";

            using (SqlConnection connection = new SqlConnection(ProductsRepository.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        ticket = new Ticket
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            Category = reader["Category"].ToString(),
                            Description = $"Электронный билет на мероприятие категории «{reader["Category"]}». Вход по уникальному коду.",
                            DateTimeInfo = "Ближайшие выходные, 19:00",
                            Venue = "Главный зал"
                        };
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Ошибка: " + ex.Message;
                    return RedirectToAction("Index", "Home");
                }
            }

            if (ticket == null) return NotFound("Билет не найден.");
            return View(ticket);
        }

        [HttpPost]
        public IActionResult Buy(int id, string name, string category, decimal price, string seat)
        {
            string userLogin = HttpContext.Session.GetString("UserLogin");
            if (string.IsNullOrEmpty(userLogin))
            {
                TempData["ErrorMessage"] = "Для оформления билета необходимо войти в аккаунт.";
                return RedirectToAction("Login", "Account");
            }

            var list = GetStoredTickets();
            list.Insert(0, new PurchasedTicket
            {
                Code = "TCK-" + new Random().Next(10000, 99999),
                EventName = name,
                Category = category,
                Price = price,
                Seat = string.IsNullOrWhiteSpace(seat) ? "Свободная рассадка" : seat,
                Buyer = userLogin,
                Date = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
            });

            HttpContext.Session.SetString("PurchasedTickets", JsonSerializer.Serialize(list));
            TempData["SuccessMessage"] = "Билет успешно оформлен!";
            return RedirectToAction("MyTickets");
        }

        [HttpGet]
        public IActionResult MyTickets()
        {
            string userLogin = HttpContext.Session.GetString("UserLogin");
            if (string.IsNullOrEmpty(userLogin))
            {
                return RedirectToAction("Login", "Account");
            }

            var all = GetStoredTickets();
            var my = all.FindAll(t => t.Buyer == userLogin);
            return View(my);
        }

        private List<PurchasedTicket> GetStoredTickets()
        {
            string raw = HttpContext.Session.GetString("PurchasedTickets");
            if (string.IsNullOrEmpty(raw)) return new List<PurchasedTicket>();
            return JsonSerializer.Deserialize<List<PurchasedTicket>>(raw) ?? new List<PurchasedTicket>();
        }
    }
}
