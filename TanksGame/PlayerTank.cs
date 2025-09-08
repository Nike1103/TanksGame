namespace TanksGame
{
    public class PlayerTank : Tank
    {
        public PlayerTank(int x, int y, Direction direction) : base(x, y, direction)
        {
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

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(symbol);
            Console.ResetColor();
        }
    }
}