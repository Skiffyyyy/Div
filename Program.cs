
using Task3;
Console.ForegroundColor = ConsoleColor.Green;

//Print
PrinterService Print = new PrinterService();
Print.PrintName();

//Calculator
Calculator calc = new Calculator();
Console.WriteLine("Total number: " + calc.ReturnTall(2, 5));
Console.WriteLine("Multiply: " + calc.ReturnNumber(6, 9));
Console.WriteLine("Resultat: " + calc.Calculate(6, 9));

//Hobby
HobbyService hobby = new HobbyService();
hobby.RandomHobby();
hobby.GiveHobby();

//Day
DayService dayservice = new DayService();
int dagnr = dayservice.AskForDay();
dayservice.PrintDayName(dagnr);

//Cat
List<Cat> catlist = new List<Cat>
{
	new Cat("Pus",19,"grey"),
	new Cat("Sofus",3,"Orange"),
};
catlist.Add(new Cat("Molly", 8, "Brown"));
foreach (Cat cat in catlist)
{
	cat.PrintInfo();
}


int a = 5;
decimal b = 3;
decimal sum = a + b;

Console.WriteLine("Summen er:" + sum);

