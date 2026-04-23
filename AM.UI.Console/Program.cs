using System;
using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Services;
/*
// ✈️ Création Plane
Plane p1 = new Plane
{
    PlaneId = 1,
    Capacity = 180,
    ManufactureDate = new DateTime(2020, 5, 1),
    PlaneType = PlaneType.Airbus
};

Plane p2 = new Plane
{
    PlaneId = 2,
    Capacity = 250,
    ManufactureDate = new DateTime(2018, 3, 10),
    PlaneType = PlaneType.Boeing
};

// 🛫 Création Flight
Flight f1 = new Flight
{
    FlightId = 100,
    Departure = "Tunis",
    Destination = "Paris",
    FlightDate = DateTime.Now,
    EstimatedDuration = 2.5,
    Plane = p1
};

// 👤 Passenger
Passenger passenger = new Passenger
{
    FirstName = "Yahya",
    LastName = "Karoui",
    EmailAddress = "yahya@email.com"
};

// 🧳 Traveller
Traveller traveller = new Traveller
{
    FirstName = "Ali",
    LastName = "Ben Ali",
    Nationality = "Tunisian"
};

// 👨‍✈️ Staff
Staff staff = new Staff
{
    FirstName = "Sami",
    LastName = "Trabelsi",
    Function = "Pilot",
    Salary = 5000
};

// 🖨️ TEST ToString()
Console.WriteLine("=== PLANES ===");
Console.WriteLine(p1);
Console.WriteLine(p2);

Console.WriteLine("\n=== FLIGHT ===");
Console.WriteLine(f1);

Console.WriteLine("\n=== PASSENGERS ===");
Console.WriteLine(passenger);
Console.WriteLine(traveller);
Console.WriteLine(staff);

// 🧠 TEST polymorphisme
Console.WriteLine("\n=== PASSENGER TYPES ===");
Console.WriteLine(passenger.PassengerType());
Console.WriteLine(traveller.PassengerType());
Console.WriteLine(staff.PassengerType());

// 🔍 TEST CheckProfile
Console.WriteLine("\n=== CHECK PROFILE ===");
Console.WriteLine(passenger.CheckProfile("Yahya", "Karoui"));
Console.WriteLine(passenger.CheckProfile("Yahya", "Karoui", "yahya@email.com"));
Console.WriteLine(passenger.CheckProfile("Yahya"));

// ✈️ Constructeur
Plane p3 = new Plane(PlaneType.Airbus, 300, new DateTime(2022, 1, 1));
Console.WriteLine(p3);*/

// =============================
// 🔥 SERVICE + TEST DATA
// =============================

FlightMethods service = new FlightMethods();
service.Flights = TestData.listFlights;

Console.WriteLine("Flights loaded: " + service.Flights.Count);
/*
// =============================
// TEST FOR
// =============================
Console.WriteLine("\n=== Flight Dates to Paris (FOR) ===");

var dates = service.GetFlightDates("Paris");

foreach (var d in dates)
{
    Console.WriteLine(d);
}

// =============================
// TEST FOREACH
// =============================
Console.WriteLine("\n=== Flight Dates to Paris (FOREACH) ===");

var dates2 = service.GetFlightDatesForeach("Paris");

foreach (var d in dates2)
{
    Console.WriteLine(d);
}

// =============================
// TEST FILTER
// =============================
Console.WriteLine("\n=== Flights to Paris ===");
service.GetFlights("Destination", "Paris");

Console.WriteLine("\n=== Flights from Tunis ===");
service.GetFlights("Departure", "Tunis");

Console.WriteLine("\n=== Flights with Airbus ===");
service.GetFlights("PlaneType", "Airbus");

Console.WriteLine("\n=== Flights with Airbus ===");
service.GetFlights("PlaneType", "Airbus");

Console.WriteLine("\n=== Filter by FlightId ===");
service.GetFlights("FlightId", "1");

Console.WriteLine("\n=== Filter by Duration ===");
service.GetFlights("EstimatedDuration", "110");

Console.WriteLine("\n=== Filter by Date ===");
service.GetFlights("FlightDate", "2022-01-01");

Console.WriteLine("\n=== Filter by Arrival ===");
service.GetFlights("EffectiveArrival", "2022-01-01");*/


// =============================
// 1️⃣ GetFlightDates LINQ
// =============================
Console.WriteLine("\n=== GetFlightDates LINQ (Madrid) ===");
var dates = service.GetFlightDatesLinq("Madrid");

foreach (var d in dates)
{
    Console.WriteLine(d);
}

// =============================
// 2️⃣ ShowFlightDetails
// =============================
Console.WriteLine("\n=== Flights of plane1 ===");
service.ShowFlightDetails(TestData.plane1);

// =============================
// 3️⃣ ProgrammedFlightNumber
// =============================
Console.WriteLine("\n=== Flights in 7 days ===");
Console.WriteLine(service.ProgrammedFlightNumber(new DateTime(2022, 1, 1)));

// =============================
// 4️⃣ DurationAverage
// =============================
Console.WriteLine("\n=== Average duration Paris ===");
Console.WriteLine(service.DurationAverage("Paris"));

// =============================
// 5️⃣ OrderedDurationFlights
// =============================
Console.WriteLine("\n=== Flights ordered by duration ===");
var ordered = service.OrderedDurationFlights();

foreach (var f in ordered)
{
    Console.WriteLine($"{f} - {f.EstimatedDuration}");
}

// =============================
// 6️⃣ LongestFlight
// =============================
Console.WriteLine("\n=== Longest Flight ===");
Console.WriteLine(service.LongestFlight());

// =============================
// 7️⃣ SeniorTravellers
// =============================
Console.WriteLine("\n=== Top 3 oldest travellers ===");
var flightWithPassengers = service.Flights.First(f => f.Passengers != null);

var seniors = service.SeniorTravellers(flightWithPassengers);

foreach (var t in seniors)
{
    Console.WriteLine($"{t.FirstName} - {t.BirthDate}");
}

// =============================
// 8️⃣ DestinationGroupedFlights
// =============================
Console.WriteLine("\n=== Grouped Flights ===");
service.DestinationGroupedFlights();

// =============================
// 9️⃣ FlightCountByDestination
// =============================
Console.WriteLine("\n=== Flight count by destination ===");
service.FlightCountByDestination();

// =============================
// 🔟 MostOccupiedFlight
// =============================
Console.WriteLine("\n=== Most occupied flight ===");
Console.WriteLine(service.MostOccupiedFlight());

// =============================
// 1️⃣1️⃣ GetDestinations
// =============================
Console.WriteLine("\n=== Distinct destinations ===");
var dests = service.GetDestinations();

foreach (var d in dests)
{
    Console.WriteLine(d);
}

// =============================
// 1️⃣2️⃣ ExistsParisFlight
// =============================
Console.WriteLine("\n=== Exists Paris Flight ===");
Console.WriteLine(service.ExistsParisFlight());

// =============================
// 1️⃣3️⃣ Extension Method
// =============================
Console.WriteLine("\n=== Extension Method ===");

Passenger p = new Passenger
{
    FirstName = "yahya",
    LastName = "karoui"
};

Console.WriteLine(p.UpperFullName());