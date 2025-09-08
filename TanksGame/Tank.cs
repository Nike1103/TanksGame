using System;

namespace TanksGame
{
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    public abstract class Tank
    {
        public int X { get; protected set; }
        public int Y { get; protected set; }
        public Direction CurrentDirection { get; protected set; }
        public int Health { get; protected set; }

        protected DateTime lastMoveTime;
        protected DateTime lastShotTime;
        protected Random random;

        protected Tank(int x, int y, Direction direction)
        {
            X = x;
            Y = y;
            CurrentDirection = direction;
            Health = 3;
            lastMoveTime = DateTime.Now;
            lastShotTime = DateTime.Now;
            random = new Random();
        }

        public virtual void Move(Direction direction, Map map)
        {
            // Задержка между движениями
            if ((DateTime.Now - lastMoveTime).TotalMilliseconds < 300)
                return;

            CurrentDirection = direction;
            int newX = X;
            int newY = Y;

            switch (direction)
            {
                case Direction.Up:
                    newY--;
                    break;
                case Direction.Down:
                    newY++;
                    break;
                case Direction.Left:
                    newX--;
                    break;
                case Direction.Right:
                    newX++;
                    break;
            }

            if (map.IsCellPassable(newX, newY))
            {
                X = newX;
                Y = newY;
                lastMoveTime = DateTime.Now;
            }
        }

        public virtual Bullet Shoot()
        {
            // Задержка между выстрелами
            if ((DateTime.Now - lastShotTime).TotalMilliseconds < 800)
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

        public virtual void TakeDamage()
        {
            Health--;
        }

        public virtual void Draw()
        {
            // Базовая реализация (будет переопределена в наследниках)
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

            Console.Write(symbol);
        }
    }
}