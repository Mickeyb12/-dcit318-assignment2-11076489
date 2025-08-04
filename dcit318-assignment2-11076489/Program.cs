using System;
using System.Xml.Serialization;

class Program
{
    static void Main(string[] args)
    {   //Create instances of Dog and Cat
        Animal genericAnimal = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();

        //Call MakeSound method on each instance
        genericAnimal.MakeSound();
        dog.MakeSound();
        cat.MakeSound();
    }
}