using System;
using System.Collections.Generic;

namespace AM.ApplicationCore.Domain
{
    public static class TestData
    {
        // ✈️ PLANES
        public static Plane plane1 = new Plane
        {
            PlaneId = 1,
            Capacity = 150,
            ManufactureDate = new DateTime(2015, 2, 3),
            PlaneType = PlaneType.Boeing
        };

        public static Plane plane2 = new Plane
        {
            PlaneId = 2,
            Capacity = 250,
            ManufactureDate = new DateTime(2020, 11, 11),
            PlaneType = PlaneType.Airbus
        };

        // 👨‍✈️ STAFF
        public static Staff captain = new Staff
        {
            FirstName = "captain",
            LastName = "captain",
            EmailAddress = "Captain.captain@gmail.com",
            BirthDate = new DateTime(1965, 1, 1),
            EmploymentDate = new DateTime(1999, 1, 1),
            Salary = 99999
        };

        public static Staff hostess1 = new Staff
        {
            FirstName = "hostess1",
            LastName = "hostess1",
            EmailAddress = "hostess1.hostess1@gmail.com",
            BirthDate = new DateTime(1995, 1, 1),
            EmploymentDate = new DateTime(2020, 1, 1),
            Salary = 999
        };

        public static Staff hostess2 = new Staff
        {
            FirstName = "hostess2",
            LastName = "hostess2",
            EmailAddress = "hostess2.hostess2@gmail.com",
            BirthDate = new DateTime(1996, 1, 1),
            EmploymentDate = new DateTime(2020, 1, 1),
            Salary = 999
        };

        // 🧳 TRAVELLERS
        public static List<Traveller> travellers = new List<Traveller>
        {
            new Traveller
            {
                FirstName = "Traveller1",
                LastName = "Traveller1",
                EmailAddress = "Traveller1@gmail.com",
                BirthDate = new DateTime(1980,1,1),
                HealthInformation = "No troubles",
                Nationality = "American"
            },
            new Traveller
            {
                FirstName = "Traveller2",
                LastName = "Traveller2",
                EmailAddress = "Traveller2@gmail.com",
                BirthDate = new DateTime(1981,1,1),
                HealthInformation = "Some troubles",
                Nationality = "French"
            },
            new Traveller
            {
                FirstName = "Traveller3",
                LastName = "Traveller3",
                EmailAddress = "Traveller3@gmail.com",
                BirthDate = new DateTime(1982,1,1),
                HealthInformation = "No troubles",
                Nationality = "Tunisian"
            },
            new Traveller
            {
                FirstName = "Traveller4",
                LastName = "Traveller4",
                EmailAddress = "Traveller4@gmail.com",
                BirthDate = new DateTime(1983,1,1),
                HealthInformation = "Some troubles",
                Nationality = "American"
            },
            new Traveller
            {
                FirstName = "Traveller5",
                LastName = "Traveller5",
                EmailAddress = "Traveller5@gmail.com",
                BirthDate = new DateTime(1984,1,1),
                HealthInformation = "Some troubles",
                Nationality = "Spanish"
            }
        };

        // 🛫 FLIGHTS
        public static List<Flight> listFlights = new List<Flight>
        {
            new Flight
            {
                FlightId = 1,
                FlightDate = new DateTime(2022,1,1,15,10,10),
                Destination = "Paris",
                EffectiveArrival = new DateTime(2022,1,1,17,10,10),
                EstimatedDuration = 110,
                Plane = plane2,
                Passengers = new List<Passenger>(travellers)
            },
            new Flight
            {
                FlightId = 2,
                FlightDate = new DateTime(2022,2,1,21,10,10),
                Destination = "Paris",
                EffectiveArrival = new DateTime(2022,2,1,23,10,10),
                EstimatedDuration = 105,
                Plane = plane1
            },
            new Flight
            {
                FlightId = 3,
                FlightDate = new DateTime(2022,3,1,5,10,10),
                Destination = "Paris",
                EffectiveArrival = new DateTime(2022,3,1,6,40,10),
                EstimatedDuration = 100,
                Plane = plane1
            },
            new Flight
            {
                FlightId = 4,
                FlightDate = new DateTime(2022,4,1,6,10,10),
                Destination = "Madrid",
                EffectiveArrival = new DateTime(2022,4,1,8,10,10),
                EstimatedDuration = 130,
                Plane = plane1
            },
            new Flight
            {
                FlightId = 5,
                FlightDate = new DateTime(2022,5,1,17,10,10),
                Destination = "Madrid",
                EffectiveArrival = new DateTime(2022,5,1,18,50,10),
                EstimatedDuration = 105,
                Plane = plane1
            },
            new Flight
            {
                FlightId = 6,
                FlightDate = new DateTime(2022,6,1,20,10,10),
                Destination = "Lisbonne",
                EffectiveArrival = new DateTime(2022,6,1,22,30,10),
                EstimatedDuration = 200,
                Plane = plane2
            }
        };
    }
}