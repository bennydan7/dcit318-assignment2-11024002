using System;

namespace InheritanceOverride
{
   
    public class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }

   
    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }

    
    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("== Inheritance and Method Overriding  ==");
            Console.WriteLine();

            
            Animal animal = new Animal();
            Dog dog = new Dog();
            Cat cat = new Cat();

            Console.Write("Animal says: ");
            animal.MakeSound();

            Console.Write("Dog says: ");
            dog.MakeSound();

            Console.Write("Cat says: ");
            cat.MakeSound();

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}