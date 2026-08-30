using System;

namespace GuessNumberSolid
{

    // 1 settings

    public interface IGameSettings
    {
        int MinNumber { get; }
        int MaxNumber { get; }
        int MaxAttempts { get; }
    }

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

   
    // 2 number generation
    
    public interface INumberGenerator
    {
        int Generate(int min, int max);
    }

    public class RandomNumberGenerator : INumberGenerator
    {
        private readonly Random _random = new Random();

        public int Generate(int min, int max)
        {
            return _random.Next(min, max + 1);
        }
    }

    // Пример расширения без изменения существующего кода 
    public class FixedNumberGenerator : INumberGenerator
    {
        private readonly int _fixedNumber;
        public FixedNumberGenerator(int fixedNumber) => _fixedNumber = fixedNumber;
        public int Generate(int min, int max) => _fixedNumber;
    }

    
    // 3 Ввод / Вывод
   
    public interface IInputProvider
    {
        int ReadNumber();
    }

    public interface IOutputProvider
    {
        void WriteMessage(string message);
        void WriteLine(string message);
    }

    public class ConsoleInputProvider : IInputProvider
    {
        public int ReadNumber()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int number))
                    return number;

                Console.WriteLine("Пожалуйста, введите целое число:");
            }
        }
    }

    public class ConsoleOutputProvider : IOutputProvider
    {
        public void WriteMessage(string message) => Console.Write(message);
        public void WriteLine(string message) => Console.WriteLine(message);
    }

   
    // 4 logic
   
    public interface IGame
    {
        void Start();
    }

    public class GuessNumberGame : IGame
    {
        private readonly IGameSettings _settings;
        private readonly INumberGenerator _numberGenerator;
        private readonly IInputProvider _input;
        private readonly IOutputProvider _output;

        // Зависимости передаются через конструктор (DIP)
        public GuessNumberGame(
            IGameSettings settings,
            INumberGenerator numberGenerator,
            IInputProvider input,
            IOutputProvider output)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _numberGenerator = numberGenerator ?? throw new ArgumentNullException(nameof(numberGenerator));
            _input = input ?? throw new ArgumentNullException(nameof(input));
            _output = output ?? throw new ArgumentNullException(nameof(output));
        }

        public void Start()
        {
            int secretNumber = _numberGenerator.Generate(_settings.MinNumber, _settings.MaxNumber);
            int attemptsLeft = _settings.MaxAttempts;

            _output.WriteLine($"Я загадал число от {_settings.MinNumber} до {_settings.MaxNumber}.");
            _output.WriteLine($"У тебя есть {attemptsLeft} попыток.\n");

            while (attemptsLeft > 0)
            {
                _output.WriteMessage($"Осталось попыток: {attemptsLeft}. Твой вариант: ");
                int guess = _input.ReadNumber();

                if (guess == secretNumber)
                {
                    _output.WriteLine("\nПоздравляю! Ты угадал число!");
                    return;
                }

                if (guess < secretNumber)
                    _output.WriteLine("Загаданное число БОЛЬШЕ.");
                else
                    _output.WriteLine("Загаданное число МЕНЬШЕ.");

                attemptsLeft--;
            }

            _output.WriteLine($"\nПопытки закончились. Я загадал число {secretNumber}.");
        }
    }

    
    // 5 Точка входа
    
    class Program
    {
        static void Main(string[] args)
        {
            // Все зависимости создаём здесь и передаём в игру (Composition Root)
            IGameSettings settings = new GameSettings(minNumber: 1, maxNumber: 100, maxAttempts: 7);
            INumberGenerator generator = new RandomNumberGenerator();
            IInputProvider input = new ConsoleInputProvider();
            IOutputProvider output = new ConsoleOutputProvider();

            IGame game = new GuessNumberGame(settings, generator, input, output);
            game.Start();
        }
    }
}