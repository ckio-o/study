using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @switch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string num1 = Console.ReadLine();
            string num2 = Console.ReadLine();
            num c = new num();
            int r = c.add(num1, num2);
            Console.WriteLine(r);
        }
    }
    class num
    {
        public int add(string x, string y)
        {
            int a = 0;
            int b = 0;
            try
            {
                a = int.Parse(x);
                b = int.Parse(y);
            }
            catch (ArgumentNullException)//输入值为null报错
            {
                Console.WriteLine("不能输入空");
            }
            catch (FormatException)
            {
                Console.WriteLine("请输入数字");
            }
            catch (OverflowException)
            {
                Console.WriteLine("输入值太大了");
            }
            //catch 
            //{
            //    Console.WriteLine("error");通用简单注释
            //}
            int result = a + b;//如果不在外面定义ab 直接把intab挪到try里面会报错找不到ab的值
            return result;
        }
    }
}