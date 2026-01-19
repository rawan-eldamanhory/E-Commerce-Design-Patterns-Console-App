using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class connection
    {

        private connection() { }
        private static connection instance = null;
        private static SQLiteConnection ss= null;
        public static connection GETCONNECTION()
        {
            if(instance==null)
            {
                instance = new connection();
            }
            return instance;
        }
        public  SQLiteConnection conect()
        {
            if(ss==null)
            {
                ss = new SQLiteConnection("ENTER DATABASE PATH HERE");

                return ss;

            }
            return ss;
           
        }

    }
}
