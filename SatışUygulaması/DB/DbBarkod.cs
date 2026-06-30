using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SatışUygulaması.DB
{
    public class DbBarkod : DataBase
    {
        public string BarkodOlustur()
        {
            string barkod = "";
            string sorgu = "SELECT MAX(BarkodNo) FROM BarkodTable";

            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                conn.Open();
                object result =cmd.ExecuteScalar();
              

                if (result != null)
                {
                    int maxBarkod = (int)result + 1;
                    sorgu = "INSERT INTO BarkodTable (BarkodNo) VALUES ("+maxBarkod+")";
                    cmd.CommandText = sorgu;
                    cmd.ExecuteNonQuery();
                    barkod = maxBarkod.ToString();

                    barkod = new string('0', 11 - barkod.Length) + maxBarkod;
                    
                }
                conn.Close();
            }
            return barkod;
        }
    }
}