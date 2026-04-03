// Interface
interface IAnimal 
{
    void animalSound(); // interface method (does not have a body)
}

// Pig "implements" the IAnimal interface
class Cow : IAnimal 
{
    public void animalSound() 
    {
        // The body of animalSound() is provided here
        Console.WriteLine("The pig says: mor mor");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Cow myCow = new Cow(); // Create a Pig object
        myCow.animalSound();  // Call the abstract method
        // myPig.sleep();  // Call the regular method
    }
}