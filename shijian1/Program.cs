using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
namespace shijian1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Timer timer = new Timer();//这里timer就是事件的拥有者
            timer.Interval = 1000;
            Boy boy = new Boy();
            Girl girl = new Girl(); 
            timer.Elapsed += boy.Action;//左边是事件 +=是订阅事件的写法后面跟上事件响应者的处理器 不知道怎么创建与其匹配的事件处理器
            timer.Elapsed += girl.Action; //可以直接写出方法名然后alt+enter 用vs自动生成一个与其匹配的事件处理器
            timer.Start();//计时开始
            Console.ReadLine();
        }
        class Boy//事件的响应者
        {
            internal void Action(object sender, ElapsedEventArgs e)
            {
                Console.WriteLine("time is over");
            }
        }
        class Girl
        {
            internal void Action(object sender, ElapsedEventArgs e)
            {
                Console.WriteLine("RUN");
            }
        }

    }
}
