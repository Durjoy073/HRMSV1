using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Application.Features.Command.UpdateEmployee
{
    public class UpdateEmployeeCommand : IRequest<bool>
    {
        public string EmployeeId { get; set; }

        public string? EmployeeName { get; set; } = string.Empty;

        public string? Designation { get; set; } = string.Empty;

        public int? EmployeeAge { get; set; }
    }
}
