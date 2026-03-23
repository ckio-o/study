using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace shijian2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Form form = new Form();//form事件拥有者
            Controller controller = new Controller(form);//事件的响应者
            form .ShowDialog();
        }
    }
    class Controller 
    {
        private Form form;//privatee form类型的字段
        public Controller(Form form )//构造器ctor tab2
        {
            if (form!=null)
            {
                this.form = form;//通过this点来区分哪个是我的字段哪个是穿进来的参数
                this.form.Click += Form_Click;//事件的订阅
            }
        }
        private void Form_Click(object sender, EventArgs e)//自动生成 事件处理器
        {
            this.form.Text = DateTime.Now.ToString();
        }
    }

}
