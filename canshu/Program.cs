using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace canshu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student stu = new Student();
            int y = 100;
            stu.Add(y);
            Console.WriteLine(y);//输出还是100 因为intx是传值参数 他只是在 ADD方面里面有个副本对副本进行加1 而y本身不变
        }
   class Student
        {
            public void Add(int x)//值参数
            {
                x = x + 1; 
                Console.WriteLine(x);
            }
        }
    }
}
