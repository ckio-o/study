using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ifelse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 80;

            string str = (x>=60) ? "pass":"over";//三元运算符最简化版本 为了方便读把条件括号括起来
            //分隔开---------
            string str = string.Empty;
            str = x >= 60 ? "pass":"over";//简化版本1代替下面的if else 读为str =x大于等于60吗 如果不大于输入:左边的大于输出右边的
            //分隔开---------
            Console.WriteLine(str);
        //    if (x >= 60)
        //    {
        //        Console.WriteLine("pass");
        //    }
        //    else
        //    {
        //        Console.WriteLine("over");
        //    }
        }
    }
 }

