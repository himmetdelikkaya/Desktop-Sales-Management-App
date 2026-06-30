using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SatışUygulaması.DB
{
    public class DataBase
    {
       public SqlConnection conn;
       public SqlCommand cmd;
        public DataBase()
        {
            conn = new SqlConnection("Server=localhost\\MSSQLSERVER01;Database=UrunDb;Trusted_Connection=True;");
        }
    }
}