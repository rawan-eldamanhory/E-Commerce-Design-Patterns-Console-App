using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public  class invoice
    {
        int delivery = 15;
        public void invoice1(string name ,string product,int  price)
        {
            int result = price + delivery;
            Console.WriteLine("     customer name     | "+name );
            Console.WriteLine("     order detiales    |      price  ");
            Console.WriteLine("    '" + product + "'               |   '" + price + "'   ");
            Console.WriteLine("     delivery          |      '" + delivery + "'   ");
            Console.WriteLine("     ---------------------------------------------- ");
            Console.WriteLine("       total                 '" +   result + "'");


        }
    }
}
