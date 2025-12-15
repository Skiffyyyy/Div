using System;

namespace Task3
{
	internal class DayService
	{
		public int AskForDay()
		{
			int day = 0;
			bool valid = false;

			while (!valid)
			{
				Console.WriteLine("Type a number between 1-7 to get wich day it is.");
				string input = Console.ReadLine();
				valid = int.TryParse(input, out day);

				if (!valid)
					Console.WriteLine("You must write a number! Try again.\n");
			}

			return day;
		}

		public void PrintDayName(int day)
		{
			switch (day)
			{
				case 1: Console.WriteLine("Day nr.1 is Monday"); break;
				case 2: Console.WriteLine("Day nr.2 is Tuesday"); break;
				case 3: Console.WriteLine("Day nr.3 is Wednesday"); break;
				case 4: Console.WriteLine("Day nr.4 is Thursday"); break;
				case 5: Console.WriteLine("Day nr.5 is Friday"); break;
				case 6: Console.WriteLine("Day nr.6 is Saturday"); break;
				case 7: Console.WriteLine("Day nr.7 is Sunday"); break;
				default: Console.WriteLine("Invalid number. Write number between 1-7."); break;
			}
		}
	}
}