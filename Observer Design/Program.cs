using Observer_Design.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JobOrder jo = new JobOrder();
            WorkerJO itdept = new WorkerJO("IT");

            jo.JobOrderSaved += itdept.OnJobOrderReceived;

            jo.Save("nursing");
        }
    }
}
