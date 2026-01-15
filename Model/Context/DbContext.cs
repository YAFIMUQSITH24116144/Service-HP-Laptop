using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Service_HP_Laptop.Model.Context
{
    public class DbContext
    {
        private SqlConnection _conn;
        public SqlConnection Conn
        {
            get
            {
                if (_conn == null)
                {
                    _conn = new SqlConnection(
                        "Data Source=.;Initial Catalog=ServiceHPLaptopDB;Integrated Security=True");
                }
                return _conn;
            }
        }
    }
}
