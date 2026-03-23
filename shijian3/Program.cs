using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace shijian3
{
    class Program
    {
        static void Main(string[] args)
        {
            Myform form = new Myform();//事件的拥有者 form 事件相应者也是这个实例
            form.Click += form.Form_Click;//在form这个子类下面必须前面写上form.//click事件  +=事件的订阅
            form.ShowDialog();
        }
    }
    class Myform : Form//派生出来的类叫子类 这样既可以保留原有代码也可以新增加功能 form就是父类
    {
        internal void Form_Click(object sender, EventArgs e)//事件的处理器
        {
            this.Text = DateTime.Now.ToString();
        }

    }
}
