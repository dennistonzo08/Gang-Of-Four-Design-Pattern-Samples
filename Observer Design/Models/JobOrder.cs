using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design.Models
{
    public class JobOrder
    {
        public event Action<string> JobOrderSaved;

        public void Save(string deptname)
        {
            Console.WriteLine($"Request From: {deptname}");
            JobOrderSaved?.Invoke(deptname);
        }
    }
}
