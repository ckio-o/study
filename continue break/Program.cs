using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace continue_break
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int score = 0;
            int sum = 0;

            do//do语句必须执行一次
            {
                Console.WriteLine("请输入第一个数字");
                string str1 = Console.ReadLine();
                if (str1.ToLower() == "end")//.ToLower()方法将str1转化为小写 与end比较 如果等于
                {
                    break;//直接结束循环
                }
                int a = 0;
                try//判断输入是否合法
                {
                     a = int.Parse(str1);
                }
                catch 
                {
                    Console.WriteLine("请输入正确的数字");
                    continue;//如果不合法那么就终止循环重新开始一次循环
                }
                Console.WriteLine("请输入第一个数字");
                string str2 = Console.ReadLine();
                int b = 0;
                try
                {
                     b = int.Parse(str2);
                }
                catch
                {
                    Console.WriteLine("请输入正确的数字");
                    continue;
                }
                sum = a + b;
                if (sum == 100)
                {
                    score++;
                    Console.WriteLine("恭喜你回答正确 {0}+{1}={2}", a, b, sum);//引号中的花括号表示要往里面依次填入的数据
                }
                else
                {
                    Console.WriteLine("错误 游戏结束 {0}+{1}={2}", a, b, sum);
                }
            }
            while (sum == 100);//是true就循环
            Console.WriteLine("你的得分为{0}", score);
            Console.WriteLine("游戏结束");
        }
    }
}
