using System;
using System.Collections.Generic;
using System.Text;

using AM.ApplicationCore.Domain;

namespace AM.ApplicationCore.Services
{
    public static class PassengerExtension
    {
        public static string UpperFullName(this Passenger p)
        {
            return $"{p.FirstName.ToUpper()} {p.LastName.ToUpper()}";
        }
    }
}