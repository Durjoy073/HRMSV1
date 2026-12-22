using HRMSV1.Application.Interfaces;
using HRMSV1.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Application.Features.Command.CreateEmployee
{
    public class CreateEmpCommandHandler : IRequestHandler<CreateEmployeeCommand, string>
    {
        private readonly IEmployees _employee;

        public CreateEmpCommandHandler(IEmployees employee)
        {
            _employee= employee;
        }

         public async Task<string> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = new Employees
            {
                //EmployeeId = request.EmployeeId,
                EmployeeName = request.EmployeeName,
                Designation = request.Designation,
                EmployeeAge = request.EmployeeAge,
                CreationDate = request.CreationDate,
               // ModificationDate = request.ModificationDate

            };
            await _employee.AddEmployees(employee);

            return employee.EmployeeId;

        }
    }
}
