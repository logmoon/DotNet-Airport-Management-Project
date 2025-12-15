using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    public static class PassengerExtension
    {
        public static void UpperFullName(this Passenger passenger)
        {
            passenger.FirstName = char.ToUpper(passenger.FirstName[0]) + passenger.FirstName.Substring(1).ToLower();
            passenger.LastName = char.ToUpper(passenger.LastName[0]) + passenger.LastName.Substring(1).ToLower();
        }
    }
}
