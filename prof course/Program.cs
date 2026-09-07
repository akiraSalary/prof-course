using GuessNumberSolid.Interfaces;
using GuessNumberSolid.Implementations;

namespace GuessNumberSolid
{
    class Program
    {
        static void Main(string[] args)
        {
            IGameSettings settings = new GameSettings(minNumber: 1, maxNumber: 100, maxAttempts: 7);
            INumberGenerator generator = new RandomNumberGenerator();
            IInputProvider input = new ConsoleInputProvider();
            IOutputProvider output = new ConsoleOutputProvider();

            IGame game = new GuessNumberGame(settings, generator, input, output);
            game.Start();
        }
    }
}