using System;

namespace DelegatesDemo
{
    // Dispatcher class from SG p. 5-10
    class Dispatcher
    {
        public static void LogToDatabase(string msg)
        {
            Console.WriteLine("  [Database] {0}", msg);
        }

        public static void LogToFile(string msg)
        {
            Console.WriteLine("  [File]     {0}", msg);
        }

        public static void SendEmail(string msg)
        {
            Console.WriteLine("  [Email]    {0}", msg);
        }
    }
}
