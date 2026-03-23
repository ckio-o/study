using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myweituo
{
    public delegate double Calc (double x,double y);//自定义委托 格式 公开类型 delegate关键字声明是创建委托 返回值数据类型 名成( 目标参数数据类型)  委托是一种类所以要写在名称空间里面避免嵌套类
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator(); //实例化类
            Calc calc1 = new Calc(calculator.Add);//创建calc委托的实例()里面必须写委托的目标方法 并且参数列表要和之前创建calc时候一致
            Calc calc2 = new Calc(calculator.Sub);

            double a = 100;
            double b = 200;
            double c = 0;

            c = calc1(a,b);
            Console.WriteLine(c);

        }
        class Calculator
        {
            public double Add(double x, double y)
            {
                return x + y;
            }
            public double Sub(double x, double y)
            {
                return x - y;
            }
        }
    }
}
