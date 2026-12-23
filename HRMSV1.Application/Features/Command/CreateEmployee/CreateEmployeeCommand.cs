using MediatR;

namespace HRMSV1.Application.Features.Command.CreateEmployee
{
    public class CreateEmployeeCommand : IRequest<string>
    {

      //  public string EmployeeId { get; set; } = Guid.NewGuid().ToString();
        public string EmployeeName { get; set; } = string.Empty;
        public string Designation { get; set; }
        public int EmployeeAge { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
      //  public DateTime? ModificationDate { get; set; }

    }
}
