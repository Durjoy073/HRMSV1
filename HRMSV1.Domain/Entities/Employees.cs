using System;
using System.Collections.Generic;
using System.Text;

namespace HRMSV1.Domain.Entities
{
    public class Employees
    {

        public string EmployeeId { get; set; } = Guid.NewGuid().ToString();
        public string EmployeeName { get; set; } = string.Empty;
        public string Designation {  get; set; }
        public int EmployeeAge { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public DateTime? ModificationDate {  get; set; } 

    }
}
