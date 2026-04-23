using System;
using System.Collections.Generic;
using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interfaces;
using System.Linq; 
namespace AM.ApplicationCore.Services
{
    public class FlightMethods : IFlightMethods
    {
        public List<Flight> Flights { get; set; } = new List<Flight>();

        // FOR
        public List<DateTime> GetFlightDates(string destination)
        {
            List<DateTime> dates = new List<DateTime>();

            for (int i = 0; i < Flights.Count; i++)
            {
                if (Flights[i].Destination == destination)
                {
                    dates.Add(Flights[i].FlightDate);
                }
            }

            return dates;
        }

        // FOREACH
        public List<DateTime> GetFlightDatesForeach(string destination)
        {
            List<DateTime> dates = new List<DateTime>();

            foreach (var f in Flights)
            {
                if (f.Destination == destination)
                {
                    dates.Add(f.FlightDate);
                }
            }

            return dates;
        }

        // FILTER
        public void GetFlights(string filterType, string filterValue)
        {
            bool found = false;

            foreach (var f in Flights)
            {
                switch (filterType)
                {
                    case "Destination":
                        if (f.Destination == filterValue)
                        {
                            Console.WriteLine(f);
                            found = true;
                        }
                        break;

                    case "Departure":
                        if (f.Departure == filterValue)
                        {
                            Console.WriteLine(f);
                            found = true;
                        }
                        break;

                    case "PlaneType":
                        if (f.Plane.PlaneType.ToString() == filterValue)
                        {
                            Console.WriteLine(f);
                            found = true;
                        }
                        break;

                    case "FlightId":
                        if (f.FlightId.ToString() == filterValue)
                        {
                            Console.WriteLine(f);
                            found = true;
                        }
                        break;

                    case "EstimatedDuration":
                        if (f.EstimatedDuration.ToString() == filterValue)
                        {
                            Console.WriteLine(f);
                            found = true;
                        }
                        break;

                    case "FlightDate":
                        if (f.FlightDate.ToString("yyyy-MM-dd") == filterValue)
                        {
                            Console.WriteLine(f);
                            found = true;
                        }
                        break;

                    case "EffectiveArrival":
                        if (f.EffectiveArrival.ToString("yyyy-MM-dd") == filterValue)
                        {
                            Console.WriteLine(f);
                            found = true;
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid filter");
                        return;
                }
            }

            if (!found)
            {
                Console.WriteLine("No flights found");
            }
        }
        /*
        public List<DateTime> GetFlightDatesLinq(string destination)
        {
            return Flights
                .Where(f => f.Destination == destination)
                .Select(f => f.FlightDate)
                .ToList();
        }*/

        public List<DateTime> GetFlightDatesLinq(string destination)
        {
            return (from f in Flights
                    where f.Destination == destination
                    select f.FlightDate).ToList();
        }
        /*

        public void ShowFlightDetails(Plane plane)
        {
            var req = Flights
                .Where(f => f.Plane == plane)
                .Select(f => new { f.FlightDate, f.Destination });

            foreach (var item in req)
            {
                Console.WriteLine($"{item.FlightDate} - {item.Destination}");
            }
        }*/
        public void ShowFlightDetails(Plane plane)
        {
            var result = from f in Flights
                         where f.Plane == plane
                         select new { f.FlightDate, f.Destination };

            foreach (var item in result)
            {
                Console.WriteLine($"{item.FlightDate} - {item.Destination}");
            }
        }
        /*
        public int ProgrammedFlightNumber(DateTime startDate)
        {
            return Flights.Count(f =>
                f.FlightDate >= startDate &&
                f.FlightDate < startDate.AddDays(7));
        }*/
        public int ProgrammedFlightNumber(DateTime startDate)
        {
            DateTime endDate = startDate.AddDays(7);

            return (from f in Flights
                    where f.FlightDate >= startDate && f.FlightDate <= endDate
                    select f).Count();
        }/*
        public double DurationAverage(string destination)
        {
            return Flights
                .Where(f => f.Destination == destination)
                .Average(f => f.EstimatedDuration);
        }*/
        public double DurationAverage(string destination)
        {
            return (from f in Flights
                    where f.Destination == destination
                    select f.EstimatedDuration).Average();
        }
        /*
        public List<Flight> OrderedDurationFlights()
        {
            return Flights
                .OrderByDescending(f => f.EstimatedDuration)
                .ToList();
        }*/
        public List<Flight> OrderedDurationFlights()
        {
            return (from f in Flights
                    orderby f.EstimatedDuration descending
                    select f).ToList();
        }

        /*
        public Flight? LongestFlight()
        {
            return Flights
                .OrderByDescending(f => f.EstimatedDuration)
                .FirstOrDefault();
        }*/
        public Flight LongestFlight()
        {
            return (from f in Flights
                    orderby f.EstimatedDuration descending
                    select f).First();
        }

        /*
        public List<Traveller> SeniorTravellers(Flight flight)
        {
            return flight.Passengers
                .OfType<Traveller>()
                .OrderBy(t => t.BirthDate)
                .Take(3)
                .ToList();
        }*/
        public List<Traveller> SeniorTravellers(Flight flight)
        {
            return (from p in flight.Passengers
                    where p is Traveller
                    orderby p.BirthDate
                    select (Traveller)p).Take(3).ToList();
        }
        /*
        public void DestinationGroupedFlights()
        {
            var req = Flights.GroupBy(f => f.Destination);

            foreach (var g in req)
            {
                Console.WriteLine("Destination " + g.Key);

                foreach (var f in g)
                {
                    Console.WriteLine("Décollage : " + f.FlightDate);
                }
            }
        }*/
        public void DestinationGroupedFlights()
        {
            var result = from f in Flights
                         group f by f.Destination;

            foreach (var group in result)
            {
                Console.WriteLine("Destination " + group.Key);

                foreach (var f in group)
                {
                    Console.WriteLine("Décollage : " + f.FlightDate);
                }
            }
        }
        /*
        public void FlightCountByDestination()
        {
            var req = Flights.GroupBy(f => f.Destination);

            foreach (var g in req)
            {
                Console.WriteLine($"{g.Key} : {g.Count()} vols");
            }
        }*/
        public void FlightCountByDestination()
        {
            var result = from f in Flights
                         group f by f.Destination;

            foreach (var g in result)
            {
                Console.WriteLine($"{g.Key} : {g.Count()}");
            }
        }
        /*
         public Flight? MostOccupiedFlight()
        {
            return Flights
                .OrderByDescending(f => f.Passengers != null ? f.Passengers.Count : 0)
                .FirstOrDefault();
        }*/
        public Flight MostOccupiedFlight()
        {
            return Flights
                .Where(f => f.Passengers != null) 
                .OrderByDescending(f => f.Passengers.Count)
                .First();
        }
        /*
         public List<string> GetDestinations()
        {
            return Flights
                .Select(f => f.Destination)
                .Distinct()
                .ToList();
        }*/

        public List<string> GetDestinations()
        {
            return (from f in Flights
                    select f.Destination).Distinct().ToList();
        }
        /*
        public bool ExistsParisFlight()
        {
            return Flights.Any(f => f.Destination == "Paris");
        }*/
        public bool ExistsParisFlight()
        {
            return (from f in Flights
                    where f.Destination == "Paris"
                    select f).Any();
        }
       
 
    }
}