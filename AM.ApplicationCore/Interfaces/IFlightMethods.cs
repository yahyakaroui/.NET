using System;
using System.Collections.Generic;
using AM.ApplicationCore.Domain;

namespace AM.ApplicationCore.Interfaces
{
    public interface IFlightMethods
    {
        List<DateTime> GetFlightDates(string destination);
        void GetFlights(string filterType, string filterValue);
        List<DateTime> GetFlightDatesForeach(string destination);
        List<DateTime> GetFlightDatesLinq(string destination);
        void ShowFlightDetails(Plane plane);
        int ProgrammedFlightNumber(DateTime startDate);
        double DurationAverage(string destination);
        List<Flight> OrderedDurationFlights();
        Flight LongestFlight();
        List<Traveller> SeniorTravellers(Flight flight);
        void DestinationGroupedFlights();
        void FlightCountByDestination();
        Flight MostOccupiedFlight();
        List<string> GetDestinations();
        bool ExistsParisFlight();
    }
}