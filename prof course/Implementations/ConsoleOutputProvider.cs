using System;
using GuessNumberSolid.Interfaces;

namespace GuessNumberSolid.Implementations
{
    public class ConsoleOutputProvider : IOutputProvider
    {
        public void WriteMessage(string message) => Console.Write(message);
        public void WriteLine(string message) => Console.WriteLine(message);
    }
}