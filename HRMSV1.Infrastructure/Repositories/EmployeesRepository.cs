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

        public async Task UpdateEmployees(Employees employee)
        {
            try
            {
                _context.Employees.Update(employee);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<Employees>> GetAllEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employees?> GetEmployeeById(string id)
        {
            try
            {
                return await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeId == id);
            }
            catch (Exception ex)
            {
                throw;
            }
            
        }

        public async Task<bool> DeleteById(string id)
        {
            try
            {
                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeId == id);
                if (employee == null)
                    return false;

                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
