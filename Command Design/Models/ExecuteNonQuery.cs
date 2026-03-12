using Command_Design.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Command_Design.Models
{
    public class ExecuteNonQuery : ICommand
    {
        MySql _sql;

        public ExecuteNonQuery(MySql sql) 
        {
            _sql = sql;
        }

        public void Execute()
        {
            _sql.ExecuteNonQuery();
        }
    }
}
