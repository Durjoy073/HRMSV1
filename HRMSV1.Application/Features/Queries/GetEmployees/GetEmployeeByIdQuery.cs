using HRMSV1.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Application.Features.Queries.GetEmployees
{
    public class GetEmployeeByIdQuery : IRequest<Employees>
    {
        public string EmployeeId { get; set; }

        public GetEmployeeByIdQuery(string employeeId)
        {
            EmployeeId = employeeId;
        }

    }
}
