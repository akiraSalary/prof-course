using System;
using GuessNumberSolid.Interfaces;

namespace GuessNumberSolid.Implementations
{
    public class RandomNumberGenerator : INumberGenerator
    {
        private readonly Random _random = new Random();

        public int Generate(int min, int max)
        {
            return _random.Next(min, max + 1);
        }
    }
}