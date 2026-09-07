using GuessNumberSolid.Interfaces;

namespace GuessNumberSolid.Implementations
{
    public class FixedNumberGenerator : INumberGenerator
    {
        private readonly int _fixedNumber;

        public FixedNumberGenerator(int fixedNumber)
        {
            _fixedNumber = fixedNumber;
        }

        public int Generate(int min, int max) => _fixedNumber;
    }
}