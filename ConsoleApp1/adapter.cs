using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1
{
    public class adapter
    {
        connection connection1 = connection.GETCONNECTION();
        DataTable dt = new DataTable();
        public adapter() 
        {
          
        }


        public int currencyChange(string balance)

        {
            int currency;
            string balance2 = balance.Trim();

            string holder = balance2[balance2.Length - 1].ToString();

            try
            {
                currency = int.Parse(balance.Substring(0, balance.Length - 1));
            }
            catch
            {
                currency = 1510;
            }

            if (holder == "$")
            {
                currency = USD_to_EGP(currency);

                return currency;
            }

            else
            {
                return currency;
            }
          
        }
        public int USD_to_EGP(int currency)
        {
            return  currency * 24;
        }

        public void data()
        {
            SQLiteConnection con = connection1.conect();

            con.Open();
            SQLiteDataAdapter cmd = new SQLiteDataAdapter("select  price from product ", con);
            cmd.Fill(dt);
            foreach (DataRow s in dt.Rows)
            {
                string peices = (s[0].ToString());
                int peice = currencyChange(s[0].ToString());
                
                SQLiteCommand cmmd = new SQLiteCommand("update  product set newprice='" + peice + "'where price='"+peices+"'", con);
                cmmd.ExecuteNonQuery();
            }
            con.Close();



        }

    }
}
