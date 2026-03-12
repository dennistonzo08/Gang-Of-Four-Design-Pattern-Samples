using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton_Design.Models
{
    public class Outpatient
    {
        private static readonly Outpatient _instance = new Outpatient();

        public static Outpatient Instance
        {
            get { return _instance; }
        }

        public Outpatient()
        {
            Console.WriteLine("Outpatient is created.");
        }

        public void Register(string patientname)
        {
            Console.WriteLine($"Patient {patientname} is registered as outpatient.");
        }
    }
}
