class Calculation
{
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    
    static int MaxNumber(int num1, int num2 , int num3)
    {
        if (num1 >= num2 && num1 >= num3) 
            return num1;
        else if (num2 >= num1 && num2 >= num3)
            return num2;
        else
            return num3;
    }

    public static void Calculate()
    {
        Calculation programObj = new Calculation();
        Console.Write("Enter the first number: ");
        programObj.num1 = int.Parse(Console.ReadLine());
        Console.Write("Enter the second number: ");
        programObj.num2 = int.Parse(Console.ReadLine());
        Console.Write("Enter the third number: ");
        programObj.num3 = int.Parse(Console.ReadLine());

        int result = programObj.num1 + programObj.num2;
        int max = MaxNumber(programObj.num1, programObj.num2, programObj.num3);
        Console.WriteLine("The hightest number is: " +  max);
        Console.WriteLine("The result of (num1 + num2)11 is: " + result);

        string evenOrOdd = (result % 2 == 0) ? "even" : "odd";
        Console.WriteLine("The result of " + result + " is " + evenOrOdd);
    }
}