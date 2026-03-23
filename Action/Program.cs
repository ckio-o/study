using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateExamlp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Number num = new Number();
            Action action = new Action(num.Report);//这地方只是需要这个方法的方法名 action委托间接调用
            num.Report();//直接调用
            action.Invoke();//间接调用
            action();//简单写法

            Func<int,int,int> func1 = new Func<int,int,int >(num.Add);//func委托能直接用某个类里面的具体方法
            Func<int,int,int> func2 = new Func<int, int, int> (num.Sub);

            int x = 100;
            int y = 200;
            int z = 0;
            z = func1(x, y);//使用委托 
            Console.WriteLine(z);//出来结果就是300
        }  
        class Number
        {
            public void Report()
            {
                Console.WriteLine("我有3个方法");
            }
            public int Add(int a, int b)
            {
                int result = a + b;
                return result;

            }
            public int Sub(int a, int b)
            {
                int result = a - b;
                return result;

            }

        }
    }
}
