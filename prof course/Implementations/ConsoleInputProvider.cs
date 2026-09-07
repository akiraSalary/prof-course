using System;
using GuessNumberSolid.Interfaces;

namespace GuessNumberSolid.Implementations
{
    public class ConsoleInputProvider : IInputProvider
    {
        public int ReadNumber()
        {
            while (true)
            {
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int number))
                    return number;

                Console.WriteLine("Пожалуйста, введите целое число:");
            }
        }
    }
}