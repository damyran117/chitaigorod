using System.Collections.Generic;
using System.Linq;

namespace chitaigorod.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; } // "Admin", "Manager", "Client"
    }

    public static class UsersRepository
    {
        // Реальные данные из user_import.xlsx
        public static List<User> Users = new List<User>
        {
            // Администраторы
            new User
            {
                Id = 1,
                Login = "94d5ous@gmail.com",
                Password = "uzWC67",
                FullName = "Администратор 1",
                Role = "Admin"
            },
            new User
            {
                Id = 2,
                Login = "uth4iz@mail.com",
                Password = "2L6KZG",
                FullName = "Администратор 2",
                Role = "Admin"
            },
            new User
            {
                Id = 3,
                Login = "5d4zbu@tutanota.com",
                Password = "rwVDh9",
                FullName = "Администратор 3",
                Role = "Admin"
            },
            
            // Менеджеры
            new User
            {
                Id = 4,
                Login = "ptec8ym@yahoo.com",
                Password = "LdNyos",
                FullName = "Менеджер 1",
                Role = "Manager"
            },
            new User
            {
                Id = 5,
                Login = "1qz4kw@mail.com",
                Password = "gynQMT",
                FullName = "Менеджер 2",
                Role = "Manager"
            },
            new User
            {
                Id = 6,
                Login = "4np6se@mail.com",
                Password = "AtnDjr",
                FullName = "Менеджер 3",
                Role = "Manager"
            },
            
            // Авторизованные пользователи (Клиенты)
            new User
            {
                Id = 7,
                Login = "yzls62@outlook.com",
                Password = "JIFRCZ",
                FullName = "Клиент 1",
                Role = "Client"
            },
            new User
            {
                Id = 8,
                Login = "1diph5e@tutanota.com",
                Password = "8ntwUp",
                FullName = "Клиент 2",
                Role = "Client"
            },
            new User
            {
                Id = 9,
                Login = "tjde7c@yahoo.com",
                Password = "YOyhfR",
                FullName = "Клиент 3",
                Role = "Client"
            },
            new User
            {
                Id = 10,
                Login = "wpmrc3do@tutanota.com",
                Password = "RSbvHv",
                FullName = "Клиент 4",
                Role = "Client"
            }
        };

        // Метод проверки логина и пароля
        public static User Authenticate(string login, string password)
        {
            return Users.FirstOrDefault(u =>
                u.Login.ToLower() == login.ToLower() &&
                u.Password == password);
        }
    }
}