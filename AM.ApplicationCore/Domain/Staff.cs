using System;
using System.Collections.Generic;
using System.Text;

namespace AM.ApplicationCore.Domain
{
    public class Staff : Passenger
    {
        public DateTime EmploymentDate { get; set; }
        public string Function { get; set; }
        public double Salary { get; set; }

        public override string PassengerType()
        {
            return base.PassengerType() + " I am a Staff Member";
        }
    }
}
