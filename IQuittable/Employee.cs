using System;

// This is the Employee class.
// It uses the IQuittable interface.
public class Employee : IQuittable
{
    // This is the Quit method required by IQuittable.
    public void Quit()
    {
        // This displays a message when the employee quits.
        Console.WriteLine("The employee has quit.");
    }
}