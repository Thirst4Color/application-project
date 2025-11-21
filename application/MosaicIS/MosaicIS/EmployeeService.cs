using MosaicIS.Core.DAL.Repositories;
using System.Collections.Generic;

namespace MosaicIS.Core.BLL.Services
{
    public class EmployeeService
    {
        private EmployeeRepository _employeeRepository;

        public EmployeeService()
        {
            _employeeRepository = new EmployeeRepository();
        }

        public List<Employee> GetAllEmployees()
        {
            return _employeeRepository.GetAllEmployees();
        }
    }
}