using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SatışUygulaması.DB
{
    public class DbTerazi_islem:DataBase
    {
        public TeraziDb onek(string onek)
        {
            TeraziDb terazi = null;
            string sorgu = "SELECT * FROM TeraziTablo WHERE Ek_on_Terazi = @Ek_on_Terazi";
            cmd = new SqlCommand(sorgu,conn);
            cmd.Parameters.AddWithValue("@Ek_on_Terazi", onek );
            conn.Open();
            var okuyucu = cmd.ExecuteReader();
            
            while(okuyucu.Read())
            {
                terazi = new TeraziDb()
                {
                    Ek_on_terazi = int.Parse(okuyucu["Ek_on_Terazi"].ToString())
                };
                 
            }
            conn.Close();
            return terazi;
        }
    }
}
