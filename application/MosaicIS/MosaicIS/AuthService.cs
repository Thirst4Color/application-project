using MosaicIS.Core.Models;
using System.Collections.Generic;

namespace MosaicIS.Core.BLL.Services
{
    public class AuthService
    {
        private Dictionary<string, string> _roleFirstNames = new Dictionary<string, string>
        {
            { "admin", "Администратор" },
            { "manager", "Менеджер" },
            { "analyst", "Аналитик" }
        };

        private Dictionary<string, string> _roleLastNames = new Dictionary<string, string>
        {
            { "admin", "Системы" },
            { "manager", "Отдела продаж" },
            { "analyst", "Аналитического отдела" }
        };

        public User Login(string username, string password)
        {
            // Временная заглушка для всех ролей
            if ((username == "admin" && password == "admin") ||
                (username == "manager" && password == "manager") ||
                (username == "analyst" && password == "analyst"))
            {
                return new User
                {
                    UserID = 1,
                    Username = username,
                    Role = username, // роль = логину
                    Employee = new Employee
                    {
                        FirstName = _roleFirstNames.ContainsKey(username) ? _roleFirstNames[username] : "Пользователь",
                        LastName = _roleLastNames.ContainsKey(username) ? _roleLastNames[username] : "Системы"
                    }
                };
            }

            return null;
        }
    }
}