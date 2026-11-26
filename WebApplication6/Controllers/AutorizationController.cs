using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;

namespace WebApplication6.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View("~/Views/Home/autorization.cshtml");
        }

        [HttpPost]
        public IActionResult Login(string login, string password)
        {
            string query = "SELECT Role FROM Users WHERE Login = @log AND Password = @pass";

            using (SqlConnection connection = new SqlConnection(ProductsRepository.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@log", login ?? string.Empty);
                command.Parameters.AddWithValue("@pass", password ?? string.Empty);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        string role = result.ToString().Trim();
                        HttpContext.Session.SetString("UserLogin", login);
                        HttpContext.Session.SetString("UserRole", role);

                        if (role == "Admin" || role == "Администратор")
                        {
                            return RedirectToAction("Index", "Admin");
                        }
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Неверный логин или пароль!";
                        return RedirectToAction("Login");
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Ошибка базы данных: " + ex.Message;
                    return RedirectToAction("Login");
                }
            }
        }

        [HttpPost]
        public IActionResult Register(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                TempData["ErrorMessage"] = "Заполните логин и пароль!";
                return RedirectToAction("Login");
            }

            using (SqlConnection connection = new SqlConnection(ProductsRepository.ConnectionString))
            {
                try
                {
                    connection.Open();
                    var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Login = @log", connection);
                    checkCmd.Parameters.AddWithValue("@log", login);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        TempData["ErrorMessage"] = "Пользователь с таким логином уже существует.";
                        return RedirectToAction("Login");
                    }

                    var insertCmd = new SqlCommand(
                        "INSERT INTO Users (Login, Password, Role) VALUES (@log, @pass, 'User')", connection);
                    insertCmd.Parameters.AddWithValue("@log", login);
                    insertCmd.Parameters.AddWithValue("@pass", password);
                    insertCmd.ExecuteNonQuery();

                    HttpContext.Session.SetString("UserLogin", login);
                    HttpContext.Session.SetString("UserRole", "User");
                    return RedirectToAction("Index", "Home");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Ошибка регистрации: " + ex.Message;
                    return RedirectToAction("Login");
                }
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
