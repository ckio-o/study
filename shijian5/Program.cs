using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shijian5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer(); //事件的拥有者
            waiter waiter = new waiter();
            customer.Order += waiter.Action;//事件的订阅
            customer.Action();
            customer.PayTheBill();
        }
    }
    public class OrderEventArgs:EventArgs //如果有class事件是用来传递信息的 类名应该为事件名加EventArgs 规定如果某个类的用途是作为eventargs来用那么 要派生自 eventargs这个基类
    {
        public string CaiName { get; set; }
        public string DaXiao { get; set; }

    }

    public delegate void OrderEventHander(Customer customer,OrderEventArgs e);//规定为了声明某个事件用的需要哪个事件名字加上EventHander OrderEventArgs内的方法参数简称为e 加上eventhander表示这个委托就是专门用于声明某个事件的
    public class Customer 
    {
        private OrderEventHander orderEventHander;//使用委托类型声明一个委托类型的字段
        public event OrderEventHander Order//声明事件的格式 event是声明事件的关键字 orderEVHhander是委托类型来约束这个事件 
        {
            add//事件处理器的添加器
            {
                this.orderEventHander += value;
            }
            remove//事件处理器的移除器
            {
                this.orderEventHander -= value;
            }
        }
        public double Bill { get; set; }
        public void PayTheBill() 
        {
            Console.WriteLine("我需要付你{0}",this.Bill);
        }
        public void diancai()
        {
            if(this.orderEventHander!=null)
            {
                OrderEventArgs e = new OrderEventArgs();
                e.CaiName = "宫保鸡丁";
                e.DaXiao = "big";
                this.orderEventHander(this, e);
            }
        }
        public void Action()
        {
            Console.ReadLine();
            this.diancai();
        }
    }
    
    class waiter
    {
        public void Action(Customer customer, OrderEventArgs e)//自动生成的事件处理器
        {
            Console.WriteLine("我会给你上{0}",e.CaiName);
            double price = 10;
            switch (e.DaXiao)
            {
                case "small":
                    price = price * 0.8;        
                    break;
                case "big":
                    price = price * 1;
                    break;
                default:
                    break;
            }
            customer.Bill += price;
        }
    }
}
