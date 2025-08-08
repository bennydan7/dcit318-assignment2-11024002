using System;

namespace InterfaceDemo
{
    
    public interface IMovable
    {
        void Move();
    }

    public class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }


    public class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Interfaces Demo ===");
            Console.WriteLine();

            Car car = new Car();
            Bicycle bicycle = new Bicycle();

            
            car.Move();
            bicycle.Move();

            Console.WriteLine();

            Console.WriteLine("== Polymorphism with Interface Reference ==");
            IMovable[] movableObjects = { new Car(), new Bicycle() };

            foreach (IMovable movable in movableObjects)
            {
                movable.Move();
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}