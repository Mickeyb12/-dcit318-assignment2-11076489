using System;
using System.Xml.Serialization;

class Program
{
    static void Main(string[] args)
    // ---Inheritance and Method Overriding ---
    {   //Create instances of Dog and Cat
        Animal genericAnimal = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();

        //Call MakeSound method on each instance
        genericAnimal.MakeSound();
        dog.MakeSound();
        cat.MakeSound();

        // --- Abstract Classes and Methods ---
        Shape Circle = new Circle(5.0);
        Shape rectangle = new Rectangle(4.0, 6.0);

        Console.WriteLine("Shape Areas:");
        Console.WriteLine($"Circle Area: {Circle.GetArea():F2}");
        Console.WriteLine($"Rectangle Area: {rectangle.GetArea():F2}");
    }
}