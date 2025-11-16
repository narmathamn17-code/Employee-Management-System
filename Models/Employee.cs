using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;

namespace EmployeeApp.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public string ?EmployeeName { get; set; }
        public string ? Title { get; set; }
        public string ? Phone { get; set; }

        [EmailAddress]
        public string ?Email { get;set; }

        [Column(TypeName ="Money")]
        public decimal Salary { get; set; }

        public int Age { get;set; }
         
        public string ?Gender { get;set; }
        public string ?EmployeeType { get; set; }

        public int  EmployeeDepartmentId { get; set; }
        public  EmployeeDepartment ?EmployeeDepartment { get;set; }

        public int CountryId { get; set; }

        public Country ?Country { get; set; }
        public int StateId { get; set; }

        public State ?State { get; set; }





    }
}
