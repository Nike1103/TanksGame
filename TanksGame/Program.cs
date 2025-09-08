using System;
using System.Threading;

namespace TanksGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.Title = "Танки";

            Game game = new Game();
            game.Start();
        }
    }
}