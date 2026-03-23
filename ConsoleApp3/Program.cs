using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = default(int);
            Console.WriteLine(x);//结构体类型 结果是0因为default发现int在内存中默认存储的都是0

            Form myForm = default(Form);
            Console.WriteLine(myForm==null); //引用类型 因为这里面什么都没有 所以返回的值是空也就是null

            leven a = default(leven);
            Console.WriteLine(a);//枚举类型默认显示0 如果没有0会报错
            

        }
        enum leven
        {
            low,
            mid,
            high    
        }
    }
}
