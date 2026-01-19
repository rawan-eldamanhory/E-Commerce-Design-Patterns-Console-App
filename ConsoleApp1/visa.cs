using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public  class visa
    {
        private string id; // field
        public string ID   // property
        {
            get { return id; }
            set { id = value; }
        }
        private string pass; // field
        public string Pass  // property
        {
            get { return pass ; }
            set { pass = value; }
        }
        public visa(int id, int pass,int price )
        {
            bank ccs = new bank();
            ccs.validation(id, pass,price);
           

        }
    }
}
