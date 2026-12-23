using HRMSV1.Application.Features.Command.CreateEmployee;
using HRMSV1.Application.Features.Command.DeleteEmployee;
using HRMSV1.Application.Features.Command.UpdateEmployee;
using HRMSV1.Application.Features.Queries.GetEmployees;
using HRMSV1.Domain.Entities;
using HRMSV1.Models;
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


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(string id, UpdateEmployeeRequest request)
        {
            try
            {
                var command = new UpdateEmployeeCommand
                {
                    EmployeeId = id,
                    EmployeeName = request.EmployeeName,
                    Designation = request.Designation,
                    EmployeeAge = request.EmployeeAge
                };

                var result = await _sender.Send(command);

                if (!result)
                {
                    return NotFound();
                }

                return Ok("Employee updated successfully.");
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


        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(string id)
        {
            try
            {
                var employee = await _sender.Send(new GetEmployeeByIdQuery(id));

                if (employee == null)
                {
                    return NotFound();
                }

                return Ok(employee);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployeeById(string id)
        {
            try
            {
                var result = await _sender.Send(new DeleteEmployeeCommad(id));
                if (!result)
                {
                    return NotFound();
                }
                return Ok("Employee deleted successfully.");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
