using MosaicIS.Core.Models;
using System.Collections.Generic;
using System.Data.SQLite;

namespace MosaicIS.Core.DAL.Repositories
{
    public class UserRepository
    {
        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT u.*, e.LastName, e.FirstName, e.MiddleName 
                             FROM Users u 
                             JOIN Employees e ON u.EmployeeID = e.EmployeeID";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            UserID = reader.GetInt32(0),
                            EmployeeID = reader.GetInt32(1),
                            Username = reader.GetString(2),
                            PasswordHash = reader.GetString(3),
                            Role = reader.GetString(4),
                            CreatedDate = reader.GetDateTime(5),
                            LastLogin = reader.IsDBNull(6) ? (System.DateTime?)null : reader.GetDateTime(6),
                            Employee = new Employee
                            {
                                LastName = reader.GetString(7),
                                FirstName = reader.GetString(8),
                                MiddleName = reader.IsDBNull(9) ? null : reader.GetString(9)
                            }
                        });
                    }
                }
            }

            return users;
        }
    }
}