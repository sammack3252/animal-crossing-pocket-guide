using System;
using static System.Console;
public class Program{
    public static void Main()
    {
        Animal rosie = new Animal("Rosie", "Cat", "Cute");

        Furniture chair = new Furniture("Chair", "Natural");
        Furniture candy = new Furniture("Candy", "Cute");
        Furniture sofa = new Furniture("Sofa", "Sporty");

        Furniture[] list = new Furniture[] {chair, candy, sofa};
        WriteLine(rosie.pickFurniture(rosie, list));

        return;
    }

}

public class Animal
{
    public Animal(string name, string species, string type)
    {
        Name = name;
        Species = species;
        Type = type;
        setSnack(type);
    }
    public string Name {  get; set; }
    public string Species { get; set; }
    public string Type { get; set; }
    public string favSnack;
    public void setSnack(string Type)
    {
        switch (Type)
        {
            case "Sporty":
                favSnack = "popcorn";
                break;
            default:
                favSnack = "gold";
                break;
        }
    }
    public string pickFurniture(Animal animal, Furniture[] furnitureList)
    {
        foreach (var item in furnitureList)
        {
            if (item.Type == animal.Type)
            {
                return item.Name;
            }
        }
        return "not found";
    }
}
public class Furniture
{
    public Furniture(string name, string type)
    {
        Name = name;
        Type = type;
    }
    public string Name { get; set; }
    public string Type { get; set; }
}