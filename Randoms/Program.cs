using System;

namespace Randoms
{
	class Program
	{
		static void Main(string[] args)
		{
			var random = new Random();
			
			var num = random.Next(1,21);
			var decima = random.NextDouble();
			
				
			Console.WriteLine(num);
			Console.WriteLine(decima);
			

			Console.ReadKey();
		}
	}
}

