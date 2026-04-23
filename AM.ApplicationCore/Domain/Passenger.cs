using System;
using System.Collections.Generic;
using System.Text;

namespace AM.ApplicationCore.Domain
{
    public class Passenger
    {
        public DateTime BirthDate { get; set; }
        public string EmailAddress { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PassportNumber { get; set; }
        public string TelNumber { get; set; }

        // Polymorphisme par signature
        public bool CheckProfile(string firstName, string lastName)
        {
            return FirstName == firstName && LastName == lastName;
        }

        public bool CheckProfile(string firstName, string lastName, string email)
        {
            return FirstName == firstName && LastName == lastName && EmailAddress == email;
        }

        public bool CheckProfile(string firstName)
        {
            return FirstName == firstName;
        }

        // Polymorphisme par héritage
        public virtual string PassengerType()
        {
            return "I am a passenger";
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
