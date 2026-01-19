using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
   
    internal class Program
    {
        static void Main(string[] args)
        {

            adapter d1 = new adapter();
            d1.data();
            Console.ForegroundColor= ConsoleColor.Blue;
            Console.WriteLine("{Welcome To AMAZONE Shop}\n");
            Console.ResetColor();
            Console.WriteLine("1-[Login]");
            Console.WriteLine("2-[Register]");
            
            int selectednumber=int.Parse(Console.ReadLine());
            string name;
            string password;
            string trustpassword;
            clint g1 = new clint();
            if (selectednumber==1)
            {
                Console.Clear();
                Console.WriteLine(" [Please Enter Username] ");
               name= Console.ReadLine();
                Console.WriteLine("[Please Enter Password]");
                password= Console.ReadLine();
               
               if( g1.login(name, password) == 1)
                {
                    customer n1 = new customer();
                    notify f = new notify();
                    n1.CustomerName = name;
                    n1.Customerpass = password;
                    f.addcustomer(n1);

                    f.SetState("We have added new categories to our store. We invite you to see them and we hope you like them.");
                    needItems b = new needItems();
                    Console.WriteLine("\nselect your product need\n");
                 

                    string selctproduct = Console.ReadLine();
                    b.chooseitem(selctproduct);
                   facad f1= new facad();
                    f1.cretateorder(selctproduct, name);
                }
                //observer
              
            }
            if(selectednumber==2)
            {
                Console.Clear();
                Console.WriteLine("please enter username ");
                name = Console.ReadLine();
                Console.WriteLine("please enter password");
                password = Console.ReadLine();
                Console.WriteLine("enter password again");
                trustpassword= Console.ReadLine();
                if(password==trustpassword)
                {
                    g1.register(name, password);

                }
                else
                {
                    Console.WriteLine("password not same");
                }
                
                
            }
           
         
            
           
          
            //stock s1 = new stock();
            //if(s1.chechcount(selctproduct)>0)
            //{
            //    Console.WriteLine("done");
            //}

            //id  pass price            
            Console.ReadKey();
        }
    }
}
