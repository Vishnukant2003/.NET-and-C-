using System;
using System.Threading.Tasks;

namespace Task_in_parallal
{
    internal class Program
    {
        static async Task Main1()
        {
            //Task t1 = new Task(func1);
            //t1.Start();


            //Task t1 = new Task(func1, "passed value");//not working 
            //t1.Start();

            //Task<int> t0 = new Task<int>(func0);
            //t0.Start();
            //Task t1 = new Task()
            //Console.ReadLine();
        
        }

        static async Task Main2()
        {
            //Task t1 = Task.Run(func1);//cannot accept/take a parameter


            //Task t0 = Task.Factory.StartNew(func0, "passed value");
            //await t0;

        }

     

        static async Task func0(object o)
        {
                Console.WriteLine("funaction called "+o);

        }
        static int func1()
        {
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("function 0: "+ i);
            }
            return 0;
        }
        static async Task Main3()
        {
            int result = await GetNumberAsy();
            Console.WriteLine(result); // Outputs: 100 after a 2-second delay
        }
        static async Task<int> GetNumberAsy()
        {
            await Task.Delay(2000);
            return 100;
        }
      
    }
}
//calling a method with a return type and parameters
public class class1
{
    static void Main4()
    {
        // 1. aprroch
        //Task t1 = new Task(func3);
        //t1.Start();

        //2.approch
        //Task<int> t2 = new Task<int>(new Func<int>(func4));
        //t2.Start();

        //Task<int> t3 = Task<int>.Factory.StartNew(new Func<int>(func4));
        //Task<int> t3 = Task<int>.Factory.StartNew(func4);

        //Task t4 = new Task(func3, "task is running");//we cannot give parameter in the normal task 
        //t4.Start();
        Task<int> t5 = Task<int>.Factory.StartNew(func4);
        Console.WriteLine("after finishesh the task ");
        int retriv = t5.Result;
        Console.WriteLine(retriv);//retriv the data that store the data last return data (return 1) func4 store that and return that value
        Task t2 = new Task(func3," passing string ");
        t2.Start();
        if (!t5.IsCompleted)
        {
            t5.Wait();
            Console.WriteLine("t5 is still running after 5 seconds.");
        }

        Console.WriteLine("after");
        
        Console.ReadLine();

    }
    static void func3(object o)
    {
        for (int i = 0; i < 1000; i++)
        {
            Console.WriteLine("fucn 3 : "+ i);

        }
        Console.WriteLine(o);

    }
    static int func4()
    {
        int i = 0;
        for (; i < 1000; i++)
        {
            Console.WriteLine("function 4 "+i);

        }

        return i;

    }
    public class class2
    {
        public static async Task Main()
        {
            Task t0 = Task.Factory.StartNew(function);
            Console.WriteLine("start the main ");

            Task<int> t1 = Task.Run<int>(Func3);
            t1.ContinueWith(ContinueFunction);

        }
        static int Func3()
        {
            System.Threading.Thread.Sleep(3000);
            return 100;
        }
        static void function()
        {
            Console.WriteLine("calling the function using task");
            //Sleep(2000);
            System.Threading.Thread.Sleep(3000);
        }
        static void ContinueFunction(Task<int> t)
        {
            Console.WriteLine("task over");
            Console.WriteLine(t.Result);
        }
    }

}

