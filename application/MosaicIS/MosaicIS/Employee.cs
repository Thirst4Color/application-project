using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MosaicIS
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }
        public string BankAccount { get; set; }
        public string FamilyStatus { get; set; }
        public string HealthInfo { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}
