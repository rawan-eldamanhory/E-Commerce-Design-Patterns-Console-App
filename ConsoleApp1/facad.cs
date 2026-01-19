using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public  class facad
    {
        public void cretateorder(string product ,string name)
        {
            stock s1= new stock();
            
           int price =s1.chechcount(product);
           if(price > 0 )
            {
                invoice v1=new invoice();
                v1.invoice1(name, product, price);
                Console.WriteLine("1-done payment\n 2-stell shooping ");
                int a=int.Parse(Console.ReadLine());
                if(a==1)
                {
                    Console.WriteLine("welcome to visa ");
                    Console.WriteLine("enter your cardID:");
                    int id=int.Parse(Console.ReadLine());
                    Console.WriteLine("enter your password");
                    int pass=int.Parse(Console.ReadLine());
                    visa f1 = new visa(id, pass, price);

                }
            }

        }
    }
}
