using System;
using System.Collections.Generic;

namespace Generics.Examples;

// Generic class
public class Repository<T> : IRepository<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }

    public int Count => items.Count;

    public IEnumerable<T> GetAll()
    {
        return items;
    }
}

// Generic class with constraint
public class NumberRepository<T> where T : struct, IComparable<T>
{
    private List<T> numbers = new List<T>();

    public void Add(T number)
    {
        numbers.Add(number);
    }

    public T GetMax()
    {
        if (numbers.Count == 0)
            throw new InvalidOperationException("Repository is empty");

        T max = numbers[0];
        foreach (T number in numbers)
        {
            if (number.CompareTo(max) > 0)
                max = number;
        }
        return max;
    }
}

// Generic interface
public interface IRepository<T>
{
    void Add(T item);
    T Get(int index);
    int Count { get; }
}

// Generic method
public static class Utility
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Generics Examples ===\n");

        DemonstrateGenericClass();
        DemonstrateGenericConstraints();
        DemonstrateGenericMethods();
        DemonstrateGenericInterfaces();
    }

    static void DemonstrateGenericClass()
    {
        Console.WriteLine("1. Generic Class:");

        Repository<string> stringRepo = new Repository<string>();
        stringRepo.Add("Apple");
        stringRepo.Add("Banana");
        stringRepo.Add("Cherry");

        Console.WriteLine($"  String repository count: {stringRepo.Count}");
        Console.WriteLine($"  First item: {stringRepo.Get(0)}");

        Repository<int> intRepo = new Repository<int>();
        intRepo.Add(10);
        intRepo.Add(20);
        intRepo.Add(30);

        Console.WriteLine($"  Int repository count: {intRepo.Count}");
        Console.WriteLine($"  First item: {intRepo.Get(0)}\n");
    }

    static void DemonstrateGenericConstraints()
    {
        Console.WriteLine("2. Generic Constraints:");

        NumberRepository<int> numberRepo = new NumberRepository<int>();
        numberRepo.Add(5);
        numberRepo.Add(10);
        numberRepo.Add(3);
        numberRepo.Add(8);

        Console.WriteLine($"  Max number: {numberRepo.GetMax()}\n");
    }

    static void DemonstrateGenericMethods()
    {
        Console.WriteLine("3. Generic Methods:");

        int a = 5, b = 10;
        Console.WriteLine($"  Before swap: a = {a}, b = {b}");
        Utility.Swap(ref a, ref b);
        Console.WriteLine($"  After swap: a = {a}, b = {b}");

        string str1 = "Hello", str2 = "World";
        Console.WriteLine($"  Before swap: str1 = {str1}, str2 = {str2}");
        Utility.Swap(ref str1, ref str2);
        Console.WriteLine($"  After swap: str1 = {str1}, str2 = {str2}");

        int maxInt = Utility.Max(15, 25);
        Console.WriteLine($"  Max(15, 25) = {maxInt}");

        string maxStr = Utility.Max("Apple", "Banana");
        Console.WriteLine($"  Max(\"Apple\", \"Banana\") = {maxStr}\n");
    }

    static void DemonstrateGenericInterfaces()
    {
        Console.WriteLine("4. Generic Interfaces:");

        Repository<string> repo = new Repository<string>();
        repo.Add("Item 1");
        repo.Add("Item 2");

        IRepository<string> interfaceRepo = repo;
        Console.WriteLine($"  Count via interface: {interfaceRepo.Count}");
        Console.WriteLine($"  Get(0) via interface: {interfaceRepo.Get(0)}");
    }
}
