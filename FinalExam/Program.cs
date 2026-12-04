/*
* Name: Grayson Wininger
* Course: CSCI 1250, Section 001
* Assignment: Final Exam, Coding Questions
* Date: December 4, 2026
* 15 methods in preparation for the final exam
*/

//Question 1
using System.ComponentModel;
using System.Data;
using System.Formats.Asn1;
using System.Security.Cryptography;

static void Question1()
{
    Console.WriteLine("Welcome to CSCI 1250!");
    Console.WriteLine("My motto is \"Practice makes progress.\"");
    Console.WriteLine("Time to write some code");
}
Question1();

//Question 2
static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;
    Console.WriteLine("Item: " + itemName);
    Console.WriteLine("Quantity: " + quantity);
    Console.WriteLine("Price: " + price);
    Console.WriteLine("In stock: " + inStock);
}
Question2();

//Question 3
static void Question3()
{
    Console.Write("What is your name? ");
    string name = Convert.ToString(Console.ReadLine());
    Console.Write("How old are you? ");
    int age = int.Parse(Console.ReadLine());
    Console.WriteLine("Hello, " + name + "! Next year you will be " + (age + 1) + ".");
}
Question3();

//Question 4
static void Question4()
{
    Console.Write("First whole number: ");
    int numberOne = Convert.ToInt32(Console.ReadLine());
    Console.Write("Second whole number: ");
    int numberTwo = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(numberOne + " + " + numberTwo + " = " + (numberOne + numberTwo));
    Console.WriteLine(numberOne + " - " + numberTwo + " = " + (numberOne - numberTwo));
    Console.WriteLine(numberOne + " * " + numberTwo + " = " + (numberOne * numberTwo));
    Console.WriteLine(numberOne + " / " + numberTwo + " = " + (numberOne / numberTwo));
    Console.WriteLine(numberOne + " % " + numberTwo + " = " + (numberOne % numberTwo));
}
Question4();

//Question 5
static void Question5()
{
    Console.Write("Radius of circle: ");
    int radius = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Area: " + Math.Round(Math.PI * Math.Pow(radius, 2), 2));
}
Question5();

//Question 6
static void Question6()
{
    Console.Write("Enter your score: ");
    int score = Convert.ToInt32(Console.ReadLine());
    if (score >= 90)
    {
        Console.WriteLine("Your grade is A.");
    }
    else if (score >= 80)
    {
        Console.WriteLine("Your grade is B.");
    }
    else if (score >= 70)
    {
        Console.WriteLine("Your grade is C.");
    }
    else if (score >= 60)
    {
        Console.WriteLine("Your grade is D.");
    }
    else
    {
        Console.WriteLine("Your grade is F.");
    }
}
Question6();

//Question 7
static void Question7()
{
    Console.Write("Enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());
    if (age >= 13 && age <= 19)
    {
        Console.WriteLine("You are a teenager.");
    }
    else
    {
        Console.WriteLine("You are not a teenager.");
    }
    if (age < 12 || age >= 65)
    {
        Console.WriteLine("You get the discount ticket price.");
    }
    else
    {
        Console.WriteLine("You pay the regular ticket price.");
    }
}
Question7();

//Question 8
static void Question8()
{
    int attempts = 1;
    Console.Write("Enter the magic word: ");
    string magicWord = Convert.ToString(Console.ReadLine());
    while (magicWord != "please")
    {
        Console.Write("Try again: ");
        magicWord = Convert.ToString(Console.ReadLine());
        attempts = (attempts + 1);
    }
    Console.WriteLine("Correct! It took you " + attempts + " attempts.");
}
Question8();

//Question 9
static void Question9()
{
    Console.Write("Enter a positive whole number: ");
    int number = Convert.ToInt32(Console.ReadLine());
    int sum = 0;
    for (int i = 1; i <= number; i++)
    {
        sum += i;
    }
    Console.WriteLine("The sum of the numbers from 1 to " + number + " is " + sum + ".");

}
Question9();

//Question 10
static void Question10()
{
    Char answer;
    
    do
    {
        Console.Write("Enter a number: ");
        double number = Convert.ToDouble(Console.ReadLine());
        double doubledNumber = number * 2;
        Console.WriteLine(number + " doubled is " + doubledNumber + ".");
        Console.Write("Go again? (y/n): ");
        answer = Convert.ToChar(Console.ReadLine());
    } while (answer == 'y');

    Console.WriteLine("Goodbye!");
}
Question10();

//Question 11
static void Question11()
{
    Console.Write("How many rows? ");
    int rows = int.Parse(Console.ReadLine());
    for (int row = 1; row <= rows; row++)
    {
        for (int star = 1; star <= row; star++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

}
Question11();

//Question 12
static double CelciusToFarenheit(double celsius)
{
    return celsius * 9 / 5 + 32;
}

static void Question12()
{
    Console.Write("Temperature in Celcius: ");
    double celsius = double.Parse(Console.ReadLine());
    double farenheit = CelciusToFarenheit(celsius);
    Console.WriteLine(celsius + " Celsius is " + Math.Round(farenheit, 1) + " Farenheit.");
}
Question12();

//Question 13
static void Question13()
{
    int[] numbers = new int[5];
    for (int i = 0; i < numbers.Length; i++)
    {
        Console.Write("Enter number " + (i + 1) + ": ");
        numbers[i] = int.Parse(Console.ReadLine());
    }
    Console.WriteLine("In reverse order:");
    for (int i = numbers.Length - 1; i >= 0; i--)
    {
        Console.WriteLine(numbers[i]);
    }
}
Question13();

//Question 14
static void Question14()
{
    Console.Write("Enter a word: ");
    string word = Console.ReadLine();
    Console.WriteLine("Length: " + word.Length);
    Console.WriteLine("Uppercase: " + word.ToUpper());
    Console.WriteLine("First letter: " + word[0]);
    Console.WriteLine("Last letter: " + word[word.Length - 1]);
}
Question14();

//Question 15

static void Question15()
{
    Console.Write("Favorite food 1: ");
    string foodOne = Console.ReadLine();
    Console.Write("Favorite food 2: ");
    string foodTwo = Console.ReadLine();
    Console.Write("Favorite food 3: ");
    string foodThree = Console.ReadLine();

}
Question15();