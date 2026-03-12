using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Factory_Design.Interface;
using Factory_Design.Models;

namespace Factory_Design.Factory
{
    public class PatientFactory
    {
        public static IPatient SavePatient(string patienttype)
        {
            switch (patienttype.ToLower()) {
                case "inpatient":
                    return new Inpatient();
                case "outpatient":
                    return new Outpatient();
                default:
                    throw new Exception("ERROR");
            }
        }
    }
}
