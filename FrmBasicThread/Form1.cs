using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FrmBasicThread
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
       
        private void button1_Click(object sender, EventArgs e)
        {
            Thread threadA = new Thread(MyThreadClass1.thread1);
            threadA.Name = "threadA";
            Thread threadB = new Thread(MyThreadClass1.thread1);
            threadA.Name = "threadB";
        }
    }
}
