using HRMSV1.Application.Features.Command.CreateEmployee;
using HRMSV1.Application.Features.Queries.GetEmployees;
using HRMSV1.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace HRMSV1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HRMSController : ControllerBase
    {
        private readonly ISender _sender;

        public HRMSController(ISender sender) 
        { 
            _sender = sender;
        }


        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeCommand empcommand)
        {
            try
            {
                var employeeId = await _sender.Send(empcommand);

                return StatusCode(StatusCodes.Status201Created, new { EmployeeId = employeeId });
            }
            catch (Exception ex) 
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployee()
        {
            try
            {
                var employees = await _sender.Send(new GetAllEmployeesQuery());

                return Ok(employees);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
