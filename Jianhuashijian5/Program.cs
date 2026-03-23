using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jianhuashijian5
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
        public class OrderEventArgs : EventArgs 
        {
            public string CaiName { get; set; }
            public string DaXiao { get; set; }

        }

        //public delegate void OrderEventHander(Customer customer, OrderEventArgs e);不用去别别声明直接用,net平台准备好的eventhander这个通用委托即可
        public class Customer
        {
             public EventHandler Order;//简化版来声明这个事件代替下面注释掉的代码
            //private OrderEventHander orderEventHander;//使用委托类型声明一个委托类型的字段
            //public event OrderEventHander Order//声明事件的格式 
            //{
            //    add//事件处理器的添加器
            //    {
            //        this.orderEventHander += value;
            //    }
            //    remove//事件处理器的移除器
            //    {
            //        this.orderEventHander -= value;
            //    }
            //}
            public double Bill { get; set; }
            public void PayTheBill()
            {
                Console.WriteLine("我需要付你{0}", this.Bill);
            }
            public void diancai()
            {
                if (this.Order != null)
                {
                    OrderEventArgs e = new OrderEventArgs();
                    e.CaiName = "宫保鸡丁";
                    e.DaXiao = "big";
                    this.Order(this, e);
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
            public void Action(object sender, EventArgs e)//自动生成的事件处理器
            {
                Customer customer = sender as Customer;
                OrderEventArgs orderInfo = e as OrderEventArgs; 
                Console.WriteLine("我会给你上{0}", orderInfo.CaiName);
                double price = 10;
                switch (orderInfo.DaXiao)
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

