using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SatışUygulaması.DB
{
    public class Dbislem_islem:DataBase
    {
        public void islemListele(int id, int islemNo) {
            islemDb islemislem = null;
            string sorgu = "INSERT INTO islemtable (id, islemNo) VALUES ('@id','@islemNo')";
            cmd= new SqlCommand(sorgu,conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@islemNo", islemNo);
            conn.Open();
            cmd.ExecuteNonQuery();
           
            islemislem = new islemDb() 
            { 
               id = @id,
               islemno=islemNo,
            };
            conn.Close();
        }
    }
}