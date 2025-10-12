using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
   

    
    public interface IWorkable
    {
        void Work();
    }

   
    public interface IEatable
    {
        void Eat();
    }

    
    public interface ISleepable
    {
        void Sleep();
    }

    public class HumanWorker : IWorkable, IEatable, ISleepable
    {
        public void Work()
        {
            Console.WriteLine("Human is working...");
        }

        public void Eat()
        {
            Console.WriteLine("Human is eating...");
        }

        public void Sleep()
        {
            Console.WriteLine("Human is sleeping...");
        }
    }

    public class RobotWorker : IWorkable
    {
        public void Work()
        {
            Console.WriteLine("Robot is working tirelessly...");
        }
    }
    public class ChildWorker : IWorkable
    {
        public void Work()
        {
            Console.WriteLine("Child is working tirelessly...");
        }
    }


}
