using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public  class stock
    {
        connection connection1 = connection.GETCONNECTION();
     public stock()
        {
           
        }
        int count;
        int price;
        public int chechcount(string name )
        {
            
            SQLiteConnection con = connection1.conect();
            con.Open();
            SQLiteDataAdapter cmd = new SQLiteDataAdapter("select count,newprice from product where name ='" + name + "'", con);

            DataTable dt = new DataTable();

            cmd.Fill(dt);
           
            foreach (DataRow s in dt.Rows)
            {
                count = int.Parse(s[0].ToString());
                price = int.Parse((s[1].ToString()).ToString());
                
            }
            if(count>0)
            {
                
                count = count-1;
                SQLiteCommand cmmd= new SQLiteCommand("update product set count='"+count+"' where name='"+name+"'",con);
                cmmd.ExecuteNonQuery();

                con.Close();
                return price;
            }
            else
            {
                Console.WriteLine("out of stock");
                return -1;
            }
          
           

        }
    }
}
