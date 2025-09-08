using System;

namespace TanksGame
{
    public enum CellType
    {
        Empty,
        BrickWall,
        SteelWall,
        Water,
        DestroyedWall
    }

    public class Map
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        private CellType[,] cells;

        public Map(int width, int height, int level)
        {
            Width = width;
            Height = height;
            cells = new CellType[width, height];
            GenerateSimpleMap(level);
        }

        private void GenerateSimpleMap(int level)
        {
            Random random = new Random();

            // Заполняем всё пустыми клетками
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    cells[x, y] = CellType.Empty;
                }
            }

            // Создаем границы из кирпичных стен
            for (int x = 0; x < Width; x++)
            {
                cells[x, 0] = CellType.BrickWall;
                cells[x, Height - 1] = CellType.BrickWall;
            }

            for (int y = 0; y < Height; y++)
            {
                cells[0, y] = CellType.BrickWall;
                cells[Width - 1, y] = CellType.BrickWall;
            }

            // Создаем крест из стен, делящий карту на 4 части
            int centerX = Width / 2;
            int centerY = Height / 2;

            // Вертикальная стена (кирпичная)
            for (int y = 1; y < Height - 1; y++)
            {
                cells[centerX, y] = CellType.BrickWall;
            }

            // Горизонтальная стена (водная)
            for (int x = 1; x < Width - 1; x++)
            {
                cells[x, centerY] = CellType.Water;
            }

            // Создаем проходы в стенах
            cells[centerX, centerY - 1] = CellType.Empty;
            cells[centerX, centerY + 1] = CellType.Empty;
            cells[centerX - 1, centerY] = CellType.Empty;
            cells[centerX + 1, centerY] = CellType.Empty;

            // Добавляем несколько случайных кирпичных стен
            for (int i = 0; i < level * 3; i++)
            {
                int x = random.Next(2, Width - 2);
                int y = random.Next(2, Height - 2);

                if (x != centerX && y != centerY && cells[x, y] == CellType.Empty)
                {
                    cells[x, y] = CellType.BrickWall;
                }
            }
        }

        public bool IsCellPassable(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return false;

            return cells[x, y] == CellType.Empty ||
                   cells[x, y] == CellType.DestroyedWall;
        }

        public bool IsCellTransparent(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return false;

            return cells[x, y] == CellType.Empty ||
                   cells[x, y] == CellType.DestroyedWall ||
                   cells[x, y] == CellType.Water;
        }

        public bool CheckBulletCollision(Bullet bullet)
        {
            int x = bullet.X;
            int y = bullet.Y;

            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return true;

            switch (cells[x, y])
            {
                case CellType.BrickWall:
                    cells[x, y] = CellType.DestroyedWall;
                    return true;

                case CellType.SteelWall:
                    return true;

                case CellType.Water:
                    return false;

                default:
                    return false;
            }
        }

        public void Draw()
        {
            // Сохраняем оригинальные цвета
            var originalFg = Console.ForegroundColor;
            var originalBg = Console.BackgroundColor;

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Console.SetCursorPosition(x, y);

                    switch (cells[x, y])
                    {
                        case CellType.Empty:
                            Console.Write(" ");
                            break;
                        case CellType.BrickWall:
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            Console.Write("█");
                            break;
                        case CellType.SteelWall:
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.Write("▓");
                            break;
                        case CellType.Water:
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write("~");
                            break;
                        case CellType.DestroyedWall:
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.Write("░");
                            break;
                    }
                }
            }

            // Восстанавливаем оригинальные цвета
            Console.ForegroundColor = originalFg;
            Console.BackgroundColor = originalBg;
        }
    }
}