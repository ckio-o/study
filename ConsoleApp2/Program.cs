using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Myform myform = new Myform();
            myform.ShowDialog(); 
        }
    }
    class Myform : Form 
    {
        private TextBox textBox;
        private Button button1;//事件的拥有者 就是form的一个字段成员
        public Myform()//构造函数  事件的响应者是myform的对象
        {
            this.textBox = new TextBox();
            this.button1 = new Button();
            this.Controls.Add(this.button1);
            this.Controls. Add(this.textBox);//将控件显示在窗口
            this.button1.Click += Button1_Click;//click事件 事件的订阅
        }

        private void Button1_Click(object sender, EventArgs e)//事件处理器
        {
            this.textBox.Text = "hello  ,";
        }
    }

}
