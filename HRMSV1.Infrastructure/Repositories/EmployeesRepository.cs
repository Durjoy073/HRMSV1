using HRMSV1.Application.Interfaces;
using HRMSV1.Domain.Entities;
using HRMSV1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Infrastructure.Repositories
{
    public class EmployeesRepository :IEmployees
    {

        private readonly ApplicationDbContext _context;

        public EmployeesRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task AddEmployees(Employees employee)
        {
            try
            {
              await _context.Employees.AddAsync(employee);
                
              await  _context.SaveChangesAsync();
            }

            catch (Exception ex) 
            {
                throw;
            }
        }

        public Task UpdateEmployees(Employees employee)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Employees>> GetAllEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        public Task DeleteById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
