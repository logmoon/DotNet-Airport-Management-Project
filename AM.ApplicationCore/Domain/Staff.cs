using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AM.ApplicationCore.Domain
{
    public class Staff : Passenger
    {
        public DateTime EmploymentDate { get; set; }
        public string Function { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }

        public override void PassengerType()
        {
            Console.WriteLine("I am a Staff");
        }

        public override string ToString()
        {
            return $"Staff {FirstName} {LastName}, Function: {Function}, Salary: {Salary}, Employment Date: {EmploymentDate.ToShortDateString()}";
        }
    }
}
