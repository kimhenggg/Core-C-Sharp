class Cat
{
    private string name;
    private int age;
    private string color;

    public Cat(string catName, int catAge, string catColor)
    {
        name = catName;
        age = catAge;
        color = catColor;
    }
    
    static void Cats()
    {
        Cat cat = new Cat("Bob", 2, "white");
        Cat cat1 = new Cat("Bobby", 3, "red");
        Cat cat2 = new Cat("Bobboy", 1, "blue");
        Console.WriteLine(cat.name + " " + cat.color + " " + cat.age);
        Console.WriteLine(cat1.name + " " + cat1.color + " " + cat1.age);
        Console.WriteLine(cat2.name + " " + cat2.color + " " + cat2.age);
    }
}