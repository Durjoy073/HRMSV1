using HRMSV1.Application.Interfaces;
using MediatR;

namespace HRMSV1.Application.Features.Command.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, bool>
    {
        private readonly IEmployees _employeesRepository;
        public UpdateEmployeeCommandHandler(IEmployees employeesRepository)
        {
            _employeesRepository = employeesRepository;
        }

        public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _employeesRepository.GetEmployeeById(request.EmployeeId);
            if (employee == null)
            {
                throw new Exception($"Employee with ID {request.EmployeeId} not found.");
            }
            // Update only provided fields
            if (request.EmployeeName != null)
            {
                employee.EmployeeName = request.EmployeeName;
            }

            if (request.Designation != null)
            {
                employee.Designation = request.Designation;
            }

            if (request.EmployeeAge != null)
            {
                employee.EmployeeAge =(Int32) request.EmployeeAge;

            }
            employee.ModificationDate = DateTime.UtcNow;

            await _employeesRepository.UpdateEmployees(employee);

                  return (true);   
        }
    }
}
