using System;

namespace OOP.Examples;

// Base class
public class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    // Virtual method - can be overridden
    public virtual void MakeSound()
    {
        Console.WriteLine($"{Name} makes a sound");
    }

    public void Sleep()
    {
        Console.WriteLine($"{Name} is sleeping");
    }
}

// Derived class - Inheritance
public class Dog : Animal
{
    public string Breed { get; set; }

    public Dog(string name, int age, string breed) : base(name, age)
    {
        Breed = breed;
    }

    // Override virtual method - Polymorphism
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} barks: Woof! Woof!");
    }

    // New method specific to Dog
    public void Fetch()
    {
        Console.WriteLine($"{Name} fetches the ball");
    }
}

public class Cat : Animal
{
    public Cat(string name, int age) : base(name, age)
    {
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} meows: Meow!");
    }
}

// Interface
public interface IFlyable
{
    void Fly();
}

public interface ISwimmable
{
    void Swim();
}

// Class implementing multiple interfaces
public class Duck : Animal, IFlyable, ISwimmable
{
    public Duck(string name, int age) : base(name, age)
    {
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} quacks: Quack!");
    }

    public void Fly()
    {
        Console.WriteLine($"{Name} is flying");
    }

    public void Swim()
    {
        Console.WriteLine($"{Name} is swimming");
    }
}

// Abstract class
public abstract class Shape
{
    public abstract double CalculateArea();
    public abstract double CalculatePerimeter();

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Area: {CalculateArea()}, Perimeter: {CalculatePerimeter()}");
    }
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double CalculateArea()
    {
        return Width * Height;
    }

    public override double CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Object-Oriented Programming Examples ===\n");

        DemonstrateInheritance();
        DemonstratePolymorphism();
        DemonstrateInterfaces();
        DemonstrateAbstractClasses();
    }

    static void DemonstrateInheritance()
    {
        Console.WriteLine("1. Inheritance:");

        Dog dog = new Dog("Buddy", 3, "Golden Retriever");
        Console.WriteLine($"  Created {dog.Name}, age {dog.Age}, breed {dog.Breed}");
        dog.MakeSound(); // Calls overridden method
        dog.Sleep(); // Calls inherited method
        dog.Fetch(); // Calls Dog-specific method
        Console.WriteLine();
    }

    static void DemonstratePolymorphism()
    {
        Console.WriteLine("2. Polymorphism:");

        // Polymorphism: treating derived classes as base class
        Animal[] animals = new Animal[]
        {
            new Dog("Max", 2, "Labrador"),
            new Cat("Whiskers", 4),
            new Duck("Donald", 1)
        };

        foreach (Animal animal in animals)
        {
            // Each animal calls its own overridden MakeSound method
            animal.MakeSound();
        }
        Console.WriteLine();
    }

    static void DemonstrateInterfaces()
    {
        Console.WriteLine("3. Interfaces:");

        Duck duck = new Duck("Daffy", 2);
        duck.MakeSound();
        duck.Fly(); // IFlyable interface
        duck.Swim(); // ISwimmable interface

        // Using interface reference
        IFlyable flyable = duck;
        flyable.Fly();
        Console.WriteLine();
    }

    static void DemonstrateAbstractClasses()
    {
        Console.WriteLine("4. Abstract Classes:");

        Rectangle rect = new Rectangle(5, 3);
        rect.DisplayInfo();
        Console.WriteLine();
    }
}
