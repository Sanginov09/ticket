using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using WebApplication6.Models;

public static class ProductsRepository
{
    // Единый актуальный путь к вашей БД
    public static readonly string ConnectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\пк\Desktop\WebApplication6\WebApplication6\Database1.mdf;Integrated Security=True";

    public static List<Products> products = new List<Products>();

    public static void GetProductsAsync()
    {
        products.Clear();
        using (var connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            var command = new SqlCommand("SELECT Id, Name, Price, Category FROM [dbo].[Products]", connection);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    products.Add(new Products(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetDecimal(2),
                        reader.IsDBNull(3) ? "Общая" : reader.GetString(3)
                    ));
                }
            }
        }
    }

    public static void AddProduct(string name, decimal price, string category)
    {
        using (var connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            var command = new SqlCommand(
                "INSERT INTO [dbo].[Products] (Name, Price, Category) VALUES (@name, @price, @cat)", connection);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@price", price);
            command.Parameters.AddWithValue("@cat", string.IsNullOrWhiteSpace(category) ? "Событие" : category);
            command.ExecuteNonQuery();
        }
    }

    public static void DeleteProduct(int id)
    {
        using (var connection = new SqlConnection(ConnectionString))
        {
            connection.Open();
            var command = new SqlCommand("DELETE FROM [dbo].[Products] WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }
    }
}
