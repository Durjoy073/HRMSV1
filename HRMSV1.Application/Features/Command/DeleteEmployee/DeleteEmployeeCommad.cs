using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Application.Features.Command.DeleteEmployee
{
    public class DeleteEmployeeCommad: IRequest<bool>
    {
        public string EmployeeId { get; set; }
        public DeleteEmployeeCommad(string employeeId)
        {
            EmployeeId = employeeId;
        }
    }

    }
