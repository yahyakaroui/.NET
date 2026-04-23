using System;
using System.Collections.Generic;
using System.Text;

namespace AM.ApplicationCore.Domain
{
    public class Plane
    {
        public int Capacity { get; set; }
        public DateTime ManufactureDate { get; set; }
        public int PlaneId { get; set; }
        public PlaneType PlaneType { get; set; }

        // Relation avec Flight
        public ICollection<Flight> Flights { get; set; }

        public Plane()
        {
        }

        public override string ToString()
        {
            return $"Plane {PlaneId} - {PlaneType} - Capacity: {Capacity}";
        }
        public Plane(PlaneType pt, int capacity, DateTime date)
        {
            PlaneType = pt;
            Capacity = capacity;
            ManufactureDate = date;
        }
    }
}
