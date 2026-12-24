// Challenge 1 (solution, C# 1.0 style): adding a spider
using System;
using System.Collections;

class Animal
{
    public string Name;
    public int Legs;

    public Animal(string name, int legs)
    {
        Name = name;
        Legs = legs;
    }
}

class Program
{
    static void Main()
    {
        ArrayList animals = new ArrayList();
        animals.Add(new Animal("Cat", 4));
        animals.Add(new Animal("Parrot", 2));
        animals.Add(new Animal("Dog", 4));
        animals.Add(new Animal("Spider", 8));

        int total = 0;
        foreach (object item in animals)
        {
            Animal animal = (Animal)item;
            Console.WriteLine(animal.Name + " has " + animal.Legs + " legs");
            total = total + animal.Legs;
        }
        Console.WriteLine("Total legs: " + total);
    }
}
