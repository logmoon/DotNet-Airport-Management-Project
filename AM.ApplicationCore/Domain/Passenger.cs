using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AM.ApplicationCore.Domain
{
    public class Passenger
    {
        public int Id { get; set; }
        [Display(Name = "Date Of Birth")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }
        [StringLength(7)]
        public int PassportNumber { get; set; }
        [EmailAddress]
        public string EmailAddress { get; set; }
        [MinLength(3, ErrorMessage ="First Name must be at least 3 characters long")]
        [MaxLength(25, ErrorMessage ="First Name must be at most 25 characters long")]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [RegularExpression("^\\d{8}$")]
        public string TelNumber { get; set; }
        public virtual ICollection<Flight>? Flights { get; set; }

        public virtual ICollection<Ticket> Tickets { get; set; }

        public bool CheckProfile(string firstName, string lastName)
        {
            return FirstName.Equals(firstName) && LastName.Equals(lastName);
        }
        public bool CheckProfile(string firstName, string lastName, string emailAddress)
        {
            return FirstName.Equals(firstName) && LastName.Equals(lastName) && EmailAddress.Equals(emailAddress);
        }

        public virtual void PassengerType()
        {
            Console.WriteLine("I am a Passenger");
        }

        public override string ToString()
        {
            return $"Passenger {FirstName} {LastName}, Passport Number: {PassportNumber}, Email: {EmailAddress}, Tel: {TelNumber}, Birth Date: {BirthDate.ToShortDateString()}";
        }
    }
}
