using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Singleton_Design.Models;

namespace Singleton_Design
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inpatient patient1 = Inpatient.Instance;
            Outpatient patient2 = Outpatient.Instance;

            patient1.Register("James Brown");
            patient2.Register("Anna Beach");
        }
    }
}
