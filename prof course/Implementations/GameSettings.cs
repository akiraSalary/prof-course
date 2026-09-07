using System;
using GuessNumberSolid.Interfaces;

namespace GuessNumberSolid.Implementations
{
    public class GameSettings : IGameSettings
    {
        public int MinNumber { get; }
        public int MaxNumber { get; }
        public int MaxAttempts { get; }

        public GameSettings(int minNumber, int maxNumber, int maxAttempts)
        {
            if (minNumber >= maxNumber)
                throw new ArgumentException("MinNumber должен быть меньше MaxNumber");
            if (maxAttempts <= 0)
                throw new ArgumentException("MaxAttempts должен быть больше 0");

            MinNumber = minNumber;
            MaxNumber = maxNumber;
            MaxAttempts = maxAttempts;
        }
    }
}