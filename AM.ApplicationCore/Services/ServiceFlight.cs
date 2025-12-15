using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Services
{
    public class ServiceFlight : IServiceFlight
    {
        public List<Flight> Flights { get; set; }

        public ServiceFlight()
        {
            Flights = new List<Flight>();
        }

        public List<DateTime> GetFlightDates(string destination)
        {
            return Flights.Where(f => f.Destination == destination)
                .Select(f => f.FlightDate)
                .ToList();
        }

        public void ShowFlightDetails(Plane plane)
        {
            var flights = plane.Flights?
                .Where(f => f.Plane.PlaneId == plane.PlaneId)
                .Select(f => new { f.FlightDate, f.Destination})
                .ToList();

            foreach (var f in flights)
            {
                Console.WriteLine($"Flight to {f.Destination} at {f.FlightDate}");
            }
        }

        public int ProgrammedFlightNumber(DateTime startDate)
        {
            DateTime endDate = startDate.AddDays(7);
            return Flights.Count(f =>
                f.FlightDate >= startDate && f.FlightDate < endDate
            );
        }

        public double DurationAverage(string destination)
        {
            return Flights
                .Where(f => f.Destination == destination)
                .Select(f => f.EstimatedDuration)
                .Average();
        }

        public List<Flight> OrderedDurationFlights()
        {
            return Flights.OrderByDescending(f => f.EstimatedDuration).ToList();
        }

        public List<Passenger> SeniorTravellers(Flight flight)
        {
            return flight.Passengers
                .OfType<Passenger>()
                .OrderBy(p => p.BirthDate)
                .Take(3)
                .ToList();
        }

        public List<IGrouping<string, Flight>> DestinationGroupedFlights()
        {
            return Flights.GroupBy(f => f.Destination).ToList();
        }

        public void GetFlights(string filterType, string filterValue)
        {
            switch (filterType)
            {
                case "Destination":
                    foreach (var flight in Flights)
                    {
                        if (flight.Destination == filterValue)
                        {
                            System.Console.WriteLine(flight);
                        }
                    }
                    break;

                case "Departure":
                    foreach (var flight in Flights)
                    {
                        if (flight.Departure == filterValue)
                        {
                            System.Console.WriteLine(flight);
                        }
                    }
                    break;

                case "FlightDate":
                    foreach (var flight in Flights)
                    {
                        if (flight.FlightDate.ToString("dd/MM/yyyy") == filterValue)
                        {
                            System.Console.WriteLine(flight);
                        }
                    }
                    break;

                case "EstimatedDuration":
                    foreach (var flight in Flights)
                    {
                        if (flight.EstimatedDuration.ToString() == filterValue)
                        {
                            System.Console.WriteLine(flight);
                        }
                    }
                    break;

                default:
                    System.Console.WriteLine($"Filter type '{filterType}' is not supported.");
                    break;
            }
        }
    }
}
