namespace AM.ApplicationCore.Domain
{
    public class Flight
    {
        public string Destination { get; set; }
        public string Departure { get; set; }
        public DateTime FlightDate { get; set; }
        public double EstimatedDuration { get; set; }
        public int FlightId { get; set; }

        // Relation avec Plane
        public Plane Plane { get; set; }
        public DateTime EffectiveArrival { get; set; }
        public ICollection<Passenger> Passengers { get; set; }

        public override string ToString()
        {
            return $"Flight {FlightId} from {Departure} to {Destination}";
        }
    }
}