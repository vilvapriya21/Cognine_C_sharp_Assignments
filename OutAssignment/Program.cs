namespace OutAssignment
{
    class Program
    {
        public static void Sum(int a, int b, out int sum)
        {
            Thread.Sleep(2000);
            sum = a + b;
        }
        static void Main(string[] args)
        {
            int sum = 100;
            Console.WriteLine("Initial sum in main: " + sum);

            ManualResetEvent done = new ManualResetEvent(false);

            Thread worker = new Thread(() =>
            {
                Sum(1, 5, out sum);
                done.Set(); // Signal that sum is assigned
            });
            worker.Start();

            Thread.Sleep(1000);
            Console.WriteLine("Main thread reads sum before assignment: " + sum);

            done.WaitOne(); // Wait for worker to finish
            Console.WriteLine("Final sum after worker assigns: " + sum);
        }
    }
    //class Program
    //{
    //    public static void Sum(int a,int b, out int sum)
    //    {
    //        Thread.Sleep(2000);
    //        sum = a + b;
    //    }
    //    static void Main(string[] args)
    //    {
    //        Hell hi=new Hell(5);
    //        int sum = 100; 
    //        Console.WriteLine("Initial sum in main: " + sum);
    //        Thread worker = new Thread(() => Sum(1,5, out sum));
    //        worker.Start();
    //        Thread.Sleep(1000); 
    //        Console.WriteLine("Main thread reads sum before assignment: " + sum);
    //        worker.Join();
    //        Console.WriteLine("Final sum after worker assigns: " + sum);
    //    }
    //}
}