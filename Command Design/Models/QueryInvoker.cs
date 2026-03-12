using Command_Design.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command_Design.Models
{
    public class QueryInvoker
    {
        ICommand _command;

        public void SetCommand(ICommand cmd)
        {
            _command = cmd;
        }

        public void InvokeCommand()
        {
            _command.Execute();
        }
    }
}
