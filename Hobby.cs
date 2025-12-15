using System;

namespace Task3
{
	internal class HobbyService
	{
		private string[] Hobby = { "Toe licking", "Model kit builder", "Gaming", "Coffee Drinker", "Scrapping" };
		private Random rand = new Random();

		public void RandomHobby()
		{
			int index = rand.Next(Hobby.Length);
			Console.WriteLine("Your hobby is: " + Hobby[index]);
		}

		public void GiveHobby()
		{
			Console.WriteLine("Get new hobby by writing your name?");
			string name = Console.ReadLine();

			int index = rand.Next(Hobby.Length);
			Console.WriteLine($"{name}'s new hobby is: {Hobby[index]}");
		}
	}
}