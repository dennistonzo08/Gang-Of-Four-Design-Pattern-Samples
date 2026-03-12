using Command_Design.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command_Design.Models
{
    public class ExecuteQuery : ICommand
    {
        private MySql _sql;

        public ExecuteQuery(MySql sql)
        {
            _sql = sql;
        }

        public void Execute()
        {
            _sql.ExecuteQuery();
        }
    }
}
