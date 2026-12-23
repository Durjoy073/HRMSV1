using HRMSV1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Application.Interfaces
{
    public interface IEmployees
    {
        public Task AddEmployees(Employees employee);
        public Task UpdateEmployees(Employees employee);
        public Task<List<Employees>> GetAllEmployees();
        public Task<Employees> GetEmployeeById(string id);
        public Task<bool> DeleteById(string id);
    }
}
