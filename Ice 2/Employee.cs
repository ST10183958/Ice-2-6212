using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ice_2
{
    internal class Employee
    {
        [Required(ErrorMessage = "ID is required")]
        public int ID { get; set; }

        [StringLength(10, ErrorMessage = "First name cannot be longer than 10 characters")]
        public string FirstName { get; set; }
        public string Surname { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string Phone { get; set; }
        [Range(1000, 100000, ErrorMessage = "Salary must be between 1000 and 100000")]
        public int salary { get; set; }
    }
}
