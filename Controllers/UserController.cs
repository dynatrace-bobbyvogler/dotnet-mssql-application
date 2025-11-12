using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MvcSqlSample.Models;
using System.Collections.Generic;

namespace MvcSqlSample.Controllers
{
    public class UserController : Controller
    {
        private readonly string? _connectionString;

        public UserController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            var users = GetUsers();
            return View(users);
        }

        [HttpPost]
        public IActionResult Add(string name, string email)
        {
            AddUser(name, email);
            return RedirectToAction("Index");
        }

        private void AddUser(string name, string email)
        {
            if (string.IsNullOrEmpty(_connectionString)) return;
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            conn.Open();
            var cmd = new Microsoft.Data.SqlClient.SqlCommand("INSERT INTO Users (Name, Email) VALUES (@Name, @Email)", conn);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.ExecuteNonQuery();
        }

        private List<User> GetUsers()
        {
            var users = new List<User>();
            if (string.IsNullOrEmpty(_connectionString)) return users;
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            conn.Open();
            var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT Id, Name, Email, CreatedAt FROM Users", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    CreatedAt = reader.IsDBNull(3) ? null : reader.GetDateTime(3)
                });
            }
            return users;
        }

        [HttpGet]
        public IActionResult AllUsers()
        {
            var users = new List<User>();
            if (string.IsNullOrEmpty(_connectionString)) return View(users);
            using var conn = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
            conn.Open();
            var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT Name, Email, CreatedAt FROM Users", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Name = reader.GetString(0),
                    Email = reader.GetString(1),
                    CreatedAt = reader.IsDBNull(2) ? null : reader.GetDateTime(2)
                });
            }
            return View(users);
        }
    }
}
