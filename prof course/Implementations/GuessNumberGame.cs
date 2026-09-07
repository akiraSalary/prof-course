using System;
using GuessNumberSolid.Interfaces;

namespace GuessNumberSolid.Implementations
{
    public class GuessNumberGame : IGame
    {
        private readonly IGameSettings _settings;
        private readonly INumberGenerator _numberGenerator;
        private readonly IInputProvider _input;
        private readonly IOutputProvider _output;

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
            try
            {
                int secretNumber = _numberGenerator.Generate(_settings.MinNumber, _settings.MaxNumber);
                int attemptsLeft = _settings.MaxAttempts;

                _output.WriteLine($"Я загадал число от {_settings.MinNumber} до {_settings.MaxNumber}.");
                _output.WriteLine($"У тебя есть {attemptsLeft} попыток.\n");

                while (attemptsLeft > 0)
                {
                    _output.WriteMessage($"Осталось попыток: {attemptsLeft}. Твой вариант: ");
                    int guess = _input.ReadNumber();

                    // Проверка на диапазон
                    if (guess < _settings.MinNumber || guess > _settings.MaxNumber)
                    {
                        _output.WriteLine($"Число должно быть в диапазоне от {_settings.MinNumber} до {_settings.MaxNumber}. Попробуй ещё раз.");
                        continue;
                    }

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
            catch (Exception ex)
            {
                _output.WriteLine($"Произошла ошибка: {ex.Message}");
            }
        }
    }
}