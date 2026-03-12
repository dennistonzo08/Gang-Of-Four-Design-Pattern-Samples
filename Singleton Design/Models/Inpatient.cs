using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton_Design.Models
{
    public class Inpatient
    {
        private static readonly Inpatient _instance = new Inpatient();

        public static Inpatient Instance
        {
            get { return _instance; }
        }

        public Inpatient()
        {
            Console.WriteLine("Inpatient is created.");
        }

        public void Register(string patientname)
        {
            Console.WriteLine($"Patient {patientname} is registered as inpatient.");
        }
    }
}
