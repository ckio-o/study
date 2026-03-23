using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @if
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 60;
            if (x >= 80 && x <= 100)
            {
                Console.WriteLine("A");
            }
            else if (x >= 60)
                {
                    Console.WriteLine("b");
                }
             else if (x >= 40)
                    {
                        Console.WriteLine("c");
                    }
              else if (x >= 0)
                     {
                            Console.WriteLine("d");
                      }
               else
                        {
                            Console.WriteLine("e");
                        }
                    
                }
            }
        }
 

