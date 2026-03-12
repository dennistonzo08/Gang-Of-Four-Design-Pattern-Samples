using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command_Design.Models
{
    public class MySql
    {
        public void ExecuteQuery()
        {
            Console.WriteLine("Execute Query invoked!");
        }

        public void ExecuteNonQuery()
        {
            Console.WriteLine("Execute Non Query invoked!");
        }
    }
}
