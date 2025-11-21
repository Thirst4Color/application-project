using System.Collections.Generic;
using System.Data.SQLite;

namespace MosaicIS.Core.DAL.Repositories
{
    public class EmployeeRepository
    {
        public List<Employee> GetAllEmployees()
        {
            var employees = new List<Employee>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Employees WHERE IsActive = 1";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(new Employee
                        {
                            EmployeeID = reader.GetInt32(0),
                            LastName = reader.GetString(1),
                            FirstName = reader.GetString(2),
                            MiddleName = reader.IsDBNull(3) ? null : reader.GetString(3),
                            BirthDate = reader.GetDateTime(4),
                            PassportSeries = reader.GetString(5),
                            PassportNumber = reader.GetString(6),
                            BankAccount = reader.IsDBNull(7) ? null : reader.GetString(7),
                            FamilyStatus = reader.IsDBNull(8) ? null : reader.GetString(8),
                            HealthInfo = reader.IsDBNull(9) ? null : reader.GetString(9),
                            HireDate = reader.GetDateTime(10),
                            IsActive = reader.GetBoolean(11)
                        });
                    }
                }
            }

            return employees;
        }
    }
}