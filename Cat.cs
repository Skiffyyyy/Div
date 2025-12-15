using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Task3
{
	internal class Cat
	{
		private string name;
		private int age;
		private string color;
		public Cat(string Name, int Age, string Color)
		{
			name = Name;
			age = Age;
			color = Color;

		}
		public void PrintInfo()
		{
			Console.WriteLine(GetName());
			Console.WriteLine($"age: {age}, colro: {color}");
		}
		private string GetName()
		{
			return name;
		}
	}
}