using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Factory_Design.Interface;
using Factory_Design.Factory;

namespace Factory_Design
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPatient patient1 = PatientFactory.SavePatient("outpatient");
            patient1.Register("Dennis");

            IPatient patient2 = PatientFactory.SavePatient("inpatient");
            patient2.Register("Anna Beach");
        }
    }
}
