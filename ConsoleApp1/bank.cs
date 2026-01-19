using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1
{
    public class bank
    {
        private int[] balances= { 1000, 500, 0, 7958, 12846 };
        private   string[] names= { "mohaemd", "rewan", "reem", "alaa" };
        private int[] ids = { 202118731, 202118780, 202118890, 202118790 };
        private int[] passs= { 1212, 1334, 1515, 1489 };
        //private string name; // field
        //public string[] Name   // property
        //{
        //    get { return names; }
           
        //}
        //private string password; // field
        //public string Password   // property
        //{
        //    get { return password ; }
        //    set { password = value; }
        //}


        public bank() { }
       
        
                                                          
        private  int  chechdata(int id,int pass )
        {

           int index= Array.IndexOf(ids, id);
          if(index==-1)
            {
                Console.WriteLine("invalid");
                return -1;
            }
          else
            {
                if (passs[index]==pass)
                {
       
                    return index;
                }
                else
                {
                    Console.WriteLine("invaliad");
                }
                return -1;
            }


        }
        public void validation(int id,int pass,int price)
        {
            if (chechdata(id, pass) != -1)
            {
               int indexbalance = chechdata(id, pass);
                int balance = balances[indexbalance];

                if(balance==0)
                {
                    Console.WriteLine("balance is zero ");
                }
                if(balance<price)
                {
                    Console.WriteLine("balance no enauagh");

                }
                else
                {
                    balances[indexbalance] = balance-price;
                    Console.WriteLine("payment is done");

                }
            }
            
        }

       
    }
}
