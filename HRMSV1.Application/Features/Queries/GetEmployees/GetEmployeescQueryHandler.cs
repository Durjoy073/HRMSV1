using HRMSV1.Application.Interfaces;
using HRMSV1.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Application.Features.Queries.GetEmployees
{
    public class GetEmployeescQueryHandler : IRequestHandler<GetAllEmployeesQuery, List<Employees>>
    {
        private readonly IEmployees _employees;

        public GetEmployeescQueryHandler(IEmployees employees)
        {
            _employees = employees;
        }

        public async Task<List<Employees>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                return await _employees.GetAllEmployees();

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
    
}
