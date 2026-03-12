using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design.Models
{
    public class WorkerJO
    {
        private string _workerdeptname;

        public WorkerJO(string deptname)
        {
            _workerdeptname = deptname;
        }

        public void OnJobOrderReceived(string deptname)
        {
            Console.WriteLine($"{deptname} Department requested a Job Order to {_workerdeptname}!");
        }
    }
}
