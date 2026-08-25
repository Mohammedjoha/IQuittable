using System;

// This is the main program class.
class Program
{
    // This is where the program starts.
    static void Main(string[] args)
    {
        // This creates an Employee object.
        Employee employee = new Employee();

        // This creates an IQuittable object using the Employee object.
        // This is polymorphism because Employee implements IQuittable.
        IQuittable quittable = employee;

        // This calls the Quit method.
        quittable.Quit();

        // This keeps the console window open.
        Console.ReadLine();
    }
}