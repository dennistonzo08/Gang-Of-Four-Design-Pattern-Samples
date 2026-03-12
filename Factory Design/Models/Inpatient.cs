using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Factory_Design.Interface;

namespace Factory_Design.Models
{
    public class Inpatient : IPatient
    {
        public void Register(string patientname)
        {
            Console.WriteLine($"Patient {patientname} is registered as Inpatient.");
        }
    }
}
