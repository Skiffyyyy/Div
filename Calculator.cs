namespace Task3
{
	internal class Calculator
	{
		public int Calculate(int tall1, int tall2)
		{
			if (tall1 == tall2)
				return tall1 * tall2;

			return tall1 + tall2;
		}

		public int ReturnTall(int number1, int number2)
		{
			return number1 + number2;
		}

		public int ReturnNumber(int number1, int number2)
		{
			return number1 * number2;
		}
	}
}