using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FrmBasicThread
{
    internal class MyThreadClass1
    {
        public static void thread1()
        {
            int thrd = 1;
            do
            {
                Thread thread = Thread.CurrentThread;
                Console.WriteLine("Name of Thread: " + thread.Name + " = " + thrd);
                thrd++;
                Thread.Sleep(1500);
            } while (thrd != 6);


        }
    }
}
