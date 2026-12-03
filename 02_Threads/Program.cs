namespace _02_Threads
{
    internal class Program
    {
        static void Method()
        {
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine($"\t\t\t{i} - Hello in thread");
            }
        }
        static void Method2(object a)
        {
            Console.WriteLine($"a = {a}");
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine($"\t\t\t{i} - Hello in thread");
                Thread.Sleep(10);
            }
        }
        static void Main(string[] args)
        {
            //ThreadStart void Function()
            // ParameterizedThreadStart  void Function(object obj)
            //ThreadStart threadStart = new ThreadStart(Method);
            //Thread thread = new Thread(threadStart);

            //Thread thread = new Thread(Method); 
            //thread.Start();

            Thread thread = new Thread(Method2); 
            thread.Start("hello");


            Thread thread1 = new Thread(Method2);
            thread1.Start(150);



            //Method();//freeze
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine($"\t{i} - Hello in main");
            }

        }
    }
}
