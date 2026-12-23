using HRMSV1.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Application.Features.Command.DeleteEmployee
{
    public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommad, bool>
    {

        private readonly IEmployees _employeesRepository;

        public DeleteEmployeeCommandHandler(IEmployees employeesRepository)
        {
            _employeesRepository = employeesRepository;
        }
        public Task<bool> Handle(DeleteEmployeeCommad request, CancellationToken cancellationToken)
        {
            return _employeesRepository.DeleteById(request.EmployeeId);

        }
    }
    


    
}
