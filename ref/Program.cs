using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @ref
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int y = 1;
            change(ref y);
            Console.WriteLine(y);//y值为101因为 用ref后表示故意用ref1的作用去改变传入的值
        }
         
    static void change(ref int x)//x指向的地址和外部变量指向的内存地址 是同一个地址
        {
            x = x + 100;//当我们在方法内部的改变这个地址上的值 那么方法外部的值也被改变

        }

    }
}
