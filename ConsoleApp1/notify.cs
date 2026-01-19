using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public  class notify
    {
        //connection connection1 = connection.GETCONNECTION();
        //private List<string> cus_list = new List<string>();
        //public notify() {
        //    SQLiteConnection con = connection1.conect();
        //    SQLiteDataAdapter cmd = new SQLiteDataAdapter("select name  from data ", con);

        //    DataTable dt = new DataTable();
        //    cmd.Fill(dt);
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        cus_list.Add(dr[0].ToString());

        //    }
        //    foreach(string y in cus_list)
        //    {
        //        Console.WriteLine(y);
        //    }

        //}
        private List<customer> cus_list = new List<customer>();
        private string state;

        public void addcustomer(customer username)
        {
            cus_list.Add(username);

        }
        public void removecustomer(customer username)
        {
            cus_list.Remove(username);
        }


        public void notifcation(string state)
        {
            foreach (customer c in cus_list)
            {
                c.update(state);
            }
        }

        public void SetState(string state)
        {
            this.state = state;
            notifcation(state);
        }


    }
}
