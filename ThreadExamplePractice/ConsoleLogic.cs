using System;
using System.Collections.Generic;
using System.Text;

namespace ThreadExamplePractice
{
    public static class ConsoleLogic
    {
        public static void Run()
        {
            System.Threading.Timer timer = new System.Threading.Timer(GetTime, null, 0, 1000);

            Console.ReadKey();
        }
        static void GetTime(object? state)
        {
            Console.Clear();
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));
        }
    }
}
