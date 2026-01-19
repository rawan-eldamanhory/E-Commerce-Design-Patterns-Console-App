using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public  class clint
    {
        connection connection1 = connection.GETCONNECTION();
        public clint()
        {
           
            

        }
        public int login(string username, string password)
        {
          
            SQLiteConnection con = connection1.conect();
            con.Open();
            SQLiteDataAdapter cmd = new SQLiteDataAdapter("select * from data where name ='"+username+"' and pass='"+password+"'", con);

            DataTable dt = new DataTable();
            
            cmd.Fill(dt);
            con.Close();


            if (dt.Rows.Count ==0 ) 
            {
                Console.WriteLine("Not Valid");
                return 0;
               
            }
            else 
            {
                Console.Clear();
                Console.WriteLine($"Welcome {username}");
                return 1;
              
            }
          

        }
        public void register(string username, string password)
        {
            
            SQLiteConnection con = connection1.conect();
            con.Open();
            SQLiteCommand cmd = new SQLiteCommand("insert into data(name,pass) values('"+username+"','"+password+"')", con);
            cmd.ExecuteNonQuery();


            Console.WriteLine("Welcome " + username);


        }
    }
}
