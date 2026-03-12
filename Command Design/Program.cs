using Command_Design.Interface;
using Command_Design.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command_Design
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MySql sql = new MySql();
            QueryInvoker invoker = new QueryInvoker();

            ICommand selectcmd = new ExecuteQuery(sql);
            ICommand updatecmd = new ExecuteNonQuery(sql);

            invoker.SetCommand(selectcmd);
            invoker.InvokeCommand();

            invoker.SetCommand(updatecmd);
            invoker.InvokeCommand();
        }
    }
}
