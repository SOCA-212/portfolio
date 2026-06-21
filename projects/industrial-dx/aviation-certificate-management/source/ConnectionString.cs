using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMOEM
{
    class ConnectionString
    {
        public static string connectionstring = Environment.GetEnvironmentVariable("AMOEM_DB_CONN");
        //public static string connectionstring = @"Data Source=DESKTOP-74MM5IT\SQLEXPRESS;Initial Catalog=AMO_EMPLOYEES;Integrated Security=True";
    }
}
