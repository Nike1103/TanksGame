using System;

namespace TanksGame
{
    public class Bullet
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public Direction Direction { get; private set; }
        public Tank Owner { get; private set; }
        private DateTime lastUpdateTime;
        private double moveDelay = 0.03;

        public Bullet(int x, int y, Direction direction, Tank owner)
        {
            X = x;
            Y = y;
            Direction = direction;
            Owner = owner;
            lastUpdateTime = DateTime.Now;
        }

        public void Update(double deltaTime)
        {
            if ((DateTime.Now - lastUpdateTime).TotalSeconds < moveDelay)
                return;

            switch (Direction)
            {
                case Direction.Up:
                    Y--;
                    break;
                case Direction.Down:
                    Y++;
                    break;
                case Direction.Left:
                    X--;
                    break;
                case Direction.Right:
                    X++;
                    break;
            }

            lastUpdateTime = DateTime.Now;
        }

        public void Draw()
        {
            // Сохраняем текущую позицию курсора
            int originalLeft = Console.CursorLeft;
            int originalTop = Console.CursorTop;

            // Устанавливаем яркие цвета для пуль
            if (Owner is PlayerTank)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.BackgroundColor = ConsoleColor.Black;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.BackgroundColor = ConsoleColor.Black;
            }

            // Рисуем пулю только если в пределах экрана
            if (X >= 0 && X < Console.WindowWidth && Y >= 0 && Y < Console.WindowHeight)
            {
                Console.SetCursorPosition(X, Y);
                Console.Write('•');
            }

            // Восстанавливаем позицию и цвета
            Console.SetCursorPosition(originalLeft, originalTop);
            Console.ResetColor();
        }
    }
}