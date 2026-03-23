using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @for
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 9; i++)
            {
                for(int j = 1; j <= 9; j++)
                {
                    if (i < j)//减少重复打印
                    {
                        break;
                    }
                    Console.Write("{0}*{1}={2}\t",i,j,i*j);// \t制表位
                }
                Console.WriteLine();//只是换行

            }
        }
    }
}
