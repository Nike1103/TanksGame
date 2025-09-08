using System;

namespace TanksGame
{
    public class EnemyTank : Tank
    {
        public EnemyTank(int x, int y, Direction direction) : base(x, y, direction)
        {
        }

        public void ChangeDirectionRandomly()
        {
            CurrentDirection = (Direction)random.Next(0, 4);
        }

        public override Bullet Shoot()
        {
            // Враги стреляют чаще
            if ((DateTime.Now - lastShotTime).TotalMilliseconds < 1200)
                return null;

            lastShotTime = DateTime.Now;

            int bulletX = X;
            int bulletY = Y;

            switch (CurrentDirection)
            {
                case Direction.Up:
                    bulletY--;
                    break;
                case Direction.Down:
                    bulletY++;
                    break;
                case Direction.Left:
                    bulletX--;
                    break;
                case Direction.Right:
                    bulletX++;
                    break;
            }

            return new Bullet(bulletX, bulletY, CurrentDirection, this);
        }

        public override void Draw()
        {
            Console.SetCursorPosition(X, Y);

            char symbol = '?';
            switch (CurrentDirection)
            {
                case Direction.Up:
                    symbol = '▲';
                    break;
                case Direction.Down:
                    symbol = '▼';
                    break;
                case Direction.Left:
                    symbol = '◄';
                    break;
                case Direction.Right:
                    symbol = '►';
                    break;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(symbol);
            Console.ResetColor();
        }
    }
}