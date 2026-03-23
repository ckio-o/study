using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            teacher t = new teacher();
            Human h = t;//子类像父类转换
            h.Think();//h能找到think和eat方法找不到teach方法 即使上面吧t引用变量的地址赋值给h也不行
                     // 因为当你用一个引用变量去访问它所引用着的实例的成员时 只能访问这个变量类型它所具有的成员
                
        }
        class Animal
        {
            public void Eat()
            {
                Console.WriteLine("I'm eating");
            }
        }
        class Human : Animal //这就是Animal的子类 它会继承父类的公开方法 字段和属性 事件 嵌套类型 接口
        {
            public void Think()
            {
                Console.WriteLine("who i am");
            }
        }
        class teacher : Human
        {
            public void teach()
            {
                Console.WriteLine("teach");
            }
        }
    }
}
