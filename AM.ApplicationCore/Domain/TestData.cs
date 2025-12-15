using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    public static class TestData
    {
        // ========== PLANES ==========
        public static Plane Plane1 = new Plane
        {
            PlaneType = PlaneType.Boing,
            Capacity = 150,
            ManufactureDate = new DateTime(2015, 2, 3)
        };

        public static Plane Plane2 = new Plane
        {
            PlaneType = PlaneType.Airbus,
            Capacity = 250,
            ManufactureDate = new DateTime(2020, 11, 11)
        };

        // ========== STAFF ==========
        public static Staff Staff1 = new Staff
        {
            FirstName = "captain",
            LastName = "captain",
            EmailAddress = "Captain.captain@gmail.com",
            BirthDate = new DateTime(1965, 1, 1),
            EmploymentDate = new DateTime(1999, 1, 1),
            Salary = 99999
        };

        public static Staff Staff2 = new Staff
        {
            FirstName = "hostess1",
            LastName = "hostess1",
            EmailAddress = "hostess1.hostess1@gmail.com",
            BirthDate = new DateTime(1995, 1, 1),
            EmploymentDate = new DateTime(2020, 1, 1),
            Salary = 999
        };

        public static Staff Staff3 = new Staff
        {
            FirstName = "hostess2",
            LastName = "hostess2",
            EmailAddress = "hostess2.hostess2@gmail.com",
            BirthDate = new DateTime(1996, 1, 1),
            EmploymentDate = new DateTime(2020, 1, 1),
            Salary = 999
        };

        // ========== TRAVELLERS ==========
        public static Traveller Traveller1 = new Traveller
        {
            FirstName = "Traveller1",
            LastName = "Traveller1",
            EmailAddress = "Traveller1.Traveller1@gmail.com",
            BirthDate = new DateTime(1980, 1, 1),
            HealthInformation = "No troubles",
            TelNumber = "00000000",
            Nationality = "American"
        };

        public static Traveller Traveller2 = new Traveller
        {
            FirstName = "Traveller2",
            LastName = "Traveller2",
            EmailAddress = "Traveller2.Traveller2@gmail.com",
            BirthDate = new DateTime(1981, 1, 1),
            HealthInformation = "Some troubles",
            TelNumber = "00000000",
            Nationality = "French"
        };

        public static Traveller Traveller3 = new Traveller
        {
            FirstName = "Traveller3",
            LastName = "Traveller3",
            EmailAddress = "Traveller3.Traveller3@gmail.com",
            BirthDate = new DateTime(1982, 1, 1),
            HealthInformation = "No troubles",
            TelNumber = "00000000",
            Nationality = "Tunisian"
        };

        public static Traveller Traveller4 = new Traveller
        {
            FirstName = "Traveller4",
            LastName = "Traveller4",
            EmailAddress = "Traveller4.Traveller4@gmail.com",
            BirthDate = new DateTime(1983, 1, 1),
            HealthInformation = "Some troubles",
            TelNumber = "00000000",
            Nationality = "American"
        };

        public static Traveller Traveller5 = new Traveller
        {
            FirstName = "Traveller5",
            LastName = "Traveller5",
            EmailAddress = "Traveller5.Traveller5@gmail.com",
            BirthDate = new DateTime(1984, 1, 1),
            HealthInformation = "Some troubles",
            TelNumber = "00000000",
            Nationality = "Spanish"
        };

        // ========== FLIGHTS ==========
        public static Flight Flight1 = new Flight
        {
            FlightDate = new DateTime(2022, 1, 1, 15, 10, 10),
            Departure = "Tunis",
            Destination = "Paris",
            EffectiveArrival = new DateTime(2022, 1, 1, 17, 10, 10),
            EstimatedDuration = 110,
            Airline = "Tunisair",
            Plane = Plane2,
        };

        public static Flight Flight2 = new Flight
        {
            FlightDate = new DateTime(2022, 2, 1, 21, 10, 10),
            Departure = "Tunis",
            Destination = "Paris",
            EffectiveArrival = new DateTime(2022, 2, 1, 23, 10, 10),
            EstimatedDuration = 105,
            Airline = "Tunisair",
            Plane = Plane1
        };

        public static Flight Flight3 = new Flight
        {
            FlightDate = new DateTime(2022, 3, 1, 5, 10, 10),
            Departure = "Tunis",
            Destination = "Paris",
            EffectiveArrival = new DateTime(2022, 3, 1, 6, 40, 10),
            EstimatedDuration = 100,
            Airline = "Tunisair",
            Plane = Plane1
        };

        public static Flight Flight4 = new Flight
        {
            FlightDate = new DateTime(2022, 4, 1, 6, 10, 10),
            Departure = "Tunis",
            Destination = "Madrid",
            EffectiveArrival = new DateTime(2022, 4, 1, 8, 10, 10),
            EstimatedDuration = 130,
            Airline = "Tunisair",
            Plane = Plane1
        };

        public static Flight Flight5 = new Flight
        {
            FlightDate = new DateTime(2022, 5, 1, 17, 10, 10),
            Departure = "Tunis",
            Destination = "Madrid",
            EffectiveArrival = new DateTime(2022, 5, 1, 18, 50, 10),
            EstimatedDuration = 105,
            Airline = "Tunisair",
            Plane = Plane1
        };

        public static Flight Flight6 = new Flight
        {
            FlightDate = new DateTime(2022, 6, 1, 20, 10, 10),
            Departure = "Tunis",
            Destination = "Lisbonne",
            EffectiveArrival = new DateTime(2022, 6, 1, 22, 30, 10),
            EstimatedDuration = 200,
            Airline = "Tunisair",
            Plane = Plane2
        };

        // Initialize relationships
        static TestData()
        {
            // Add all travellers to Flight1
            Flight1.Passengers = new List<Passenger>
            {
                Traveller1, Traveller2, Traveller3, Traveller4, Traveller5
            };
        }

        // ========== LIST OF ALL FLIGHTS ==========
        public static List<Flight> listFlights = new List<Flight>
        {
            Flight1, Flight2, Flight3, Flight4, Flight5, Flight6
        };
    }
}
