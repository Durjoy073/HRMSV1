using HRMSV1.Application.Interfaces;
using HRMSV1.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Application.Features.Queries.GetEmployees
{
    public class GetEmployeesByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, Employees>
    {

        private readonly IEmployees _employeesRepository;

        public GetEmployeesByIdQueryHandler(IEmployees employeesRepository)
        {
            _employeesRepository = employeesRepository;
        }


        public async Task<Employees> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {

            var employee = await _employeesRepository.GetEmployeeById(request.EmployeeId);
            if (employee == null)
            {
                throw new Exception($"Employee with ID {request.EmployeeId} not found.");
            }
            return employee;
        }
    }
}
