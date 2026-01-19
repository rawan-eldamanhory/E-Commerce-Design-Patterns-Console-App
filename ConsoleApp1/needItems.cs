using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp1
{
    public class needItems
    {
        connection connection1 = connection.GETCONNECTION();
        DataTable dt = new DataTable();
        public needItems()
        {
            SQLiteConnection con = connection1.conect();
            
            con.Open();
            SQLiteDataAdapter cmd = new SQLiteDataAdapter("select name,price from product ", con);

           

            cmd.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine();
                for (int x = 0; x < dt.Columns.Count; x++)
                {
                    Console.Write(row[x].ToString() + " ");
                }
            }
            con.Close();
        }
        public string charr;
        public void   chooseitem(string name )
        {
            bool found = false;
         foreach(DataRow s in dt.Rows)
            {
                if (s[0].ToString() == name)
                {
                    found = true;
                    charr = name;
                    break;
                }
            }
           if(found = false)
                 {
                Console.WriteLine("wrong product");
                 }
            

        }
        
    }
    
}
