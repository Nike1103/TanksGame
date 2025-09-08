using System;
using System.Collections.Generic;
using System.Threading;

namespace TanksGame
{
    public class Game
    {
        private Map map;
        private PlayerTank player;
        private List<EnemyTank> enemies;
        private List<Bullet> bullets;
        private int level;
        private bool isGameRunning;
        private Random random;

        public Game()
        {
            random = new Random();
            bullets = new List<Bullet>();
            level = 1;
            InitializeLevel();
        }

        private void InitializeLevel()
        {
            // Создаем карту с квадратом и крестом
            map = new Map(25, 15, level);

            // Создаем игрока в безопасном месте
            player = new PlayerTank(2, 2, Direction.Right);

            // Создаем врагов (количество зависит от уровня)
            enemies = new List<EnemyTank>();
            int enemyCount = level + 1;

            // Размещаем врагов в разных квадрантах
            int[,] enemyPositions = {
                {map.Width - 3, map.Height - 3}, // правый нижний
                {map.Width - 3, 2},              // правый верхний
                {2, map.Height - 3},             // левый нижний
                {map.Width / 2 + 2, map.Height / 2 + 2} // центр
            };

            for (int i = 0; i < enemyCount && i < enemyPositions.GetLength(0); i++)
            {
                int x = enemyPositions[i, 0];
                int y = enemyPositions[i, 1];

                if (map.IsCellPassable(x, y))
                {
                    enemies.Add(new EnemyTank(x, y, (Direction)random.Next(0, 4)));
                }
            }
        }

        public void Start()
        {
            isGameRunning = true;
            DateTime lastUpdate = DateTime.Now;

            while (isGameRunning)
            {
                DateTime currentTime = DateTime.Now;
                double deltaTime = (currentTime - lastUpdate).TotalSeconds;
                lastUpdate = currentTime;

                if (Console.KeyAvailable)
                {
                    ProcessInput();
                }

                Update(deltaTime);
                Render();

                Thread.Sleep(50);

                CheckGameState();
            }

            ShowGameOver();
        }

        private void ProcessInput()
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    player.Move(Direction.Up, map);
                    break;
                case ConsoleKey.DownArrow:
                    player.Move(Direction.Down, map);
                    break;
                case ConsoleKey.LeftArrow:
                    player.Move(Direction.Left, map);
                    break;
                case ConsoleKey.RightArrow:
                    player.Move(Direction.Right, map);
                    break;
                case ConsoleKey.Spacebar:
                    Bullet newBullet = player.Shoot();
                    if (newBullet != null)
                    {
                        bullets.Add(newBullet);
                    }
                    break;
                case ConsoleKey.Enter:
                    Bullet newBullet2 = player.Shoot();
                    if (newBullet2 != null)
                    {
                        bullets.Add(newBullet2);
                    }
                    break;
                case ConsoleKey.Escape:
                    isGameRunning = false;
                    break;
            }
        }

        private void Update(double deltaTime)
        {
            // Обновляем врагов
            foreach (var enemy in enemies)
            {
                if (random.Next(100) < 15) // 15% шанс сменить направление
                {
                    enemy.ChangeDirectionRandomly();
                }

                // Двигаем врагов
                enemy.Move(enemy.CurrentDirection, map);

                // Стреляем если видим игрока (50% шанс)
                if (CanSeePlayer(enemy) && random.Next(100) < 50)
                {
                    Bullet enemyBullet = enemy.Shoot();
                    if (enemyBullet != null)
                    {
                        bullets.Add(enemyBullet);
                    }
                }
            }

            // Обновляем пули
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Update(deltaTime);

                // Проверяем столкновения пуль
                if (CheckBulletCollision(bullets[i]))
                {
                    bullets.RemoveAt(i);
                    continue;
                }

                // Удаляем пули, вышедшие за границы карты
                if (bullets[i].X < 0 || bullets[i].X >= map.Width ||
                    bullets[i].Y < 0 || bullets[i].Y >= map.Height)
                {
                    bullets.RemoveAt(i);
                }
            }
        }

        private bool CanSeePlayer(Tank enemy)
        {
            int dx = 0, dy = 0;

            switch (enemy.CurrentDirection)
            {
                case Direction.Up: dy = -1; break;
                case Direction.Down: dy = 1; break;
                case Direction.Left: dx = -1; break;
                case Direction.Right: dx = 1; break;
            }

            int x = enemy.X + dx;
            int y = enemy.Y + dy;

            // Проверяем линию видимости
            while (x >= 0 && x < map.Width && y >= 0 && y < map.Height)
            {
                if (x == player.X && y == player.Y)
                    return true;

                if (!map.IsCellTransparent(x, y))
                    return false;

                x += dx;
                y += dy;
            }

            return false;
        }

        private bool CheckBulletCollision(Bullet bullet)
        {
            // Проверяем попадание в игрока
            if (bullet.Owner is EnemyTank &&
                bullet.X == player.X && bullet.Y == player.Y)
            {
                player.TakeDamage();
                return true;
            }

            // Проверяем попадание во врагов (враги умирают с одного выстрела)
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                if (bullet.Owner is PlayerTank &&
                    bullet.X == enemies[i].X && bullet.Y == enemies[i].Y)
                {
                    enemies.RemoveAt(i); // Умирают с одного выстрела
                    return true;
                }
            }

            // Проверяем попадание в стены
            if (map.CheckBulletCollision(bullet))
            {
                return true;
            }

            return false;
        }

        private void Render()
        {
            Console.Clear();

            // Рисуем карту
            map.Draw();

            // Рисуем пули ПЕРВЫМИ (чтобы не перекрывались танками)
            foreach (var bullet in bullets)
            {
                bullet.Draw();
            }

            // Рисуем игрока
            player.Draw();

            // Рисуем врагов
            foreach (var enemy in enemies)
            {
                enemy.Draw();
            }

            // Рисуем HUD
            DrawHUD();
        }

        private void DrawHUD()
        {
            Console.SetCursorPosition(0, map.Height + 1);
            Console.WriteLine($"Уровень: {level}  Здоровье: {player.Health}  Врагов: {enemies.Count}");
            Console.WriteLine("Управление: Стрелки - движение, Пробел/Enter - стрельба, ESC - выход");
        }

        private void CheckGameState()
        {
            if (player.Health <= 0)
            {
                isGameRunning = false;
                return;
            }

            if (enemies.Count == 0)
            {
                level++;
                InitializeLevel();
                Console.Clear();
                Console.WriteLine($"Уровень {level}!");
                Thread.Sleep(2000);
            }
        }

        private void ShowGameOver()
        {
            Console.Clear();
            if (player.Health <= 0)
            {
                Console.WriteLine("ИГРА ОКОНЧЕНА! Вы проиграли.");
            }
            else
            {
                Console.WriteLine($"ПОБЕДА! Вы прошли {level} уровней!");
            }
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}