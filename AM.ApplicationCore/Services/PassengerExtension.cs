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
            return $"{char.ToUpper(p.FirstName[0]) + p.FirstName.Substring(1)} " +
                   $"{char.ToUpper(p.LastName[0]) + p.LastName.Substring(1)}";
        }
    }
}