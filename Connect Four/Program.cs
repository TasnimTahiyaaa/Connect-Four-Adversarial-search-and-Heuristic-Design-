using System;

class Program
{
    static void Main()
    {
        Board board = new Board();

        char currentPlayer = 'X';

        Console.WriteLine("================================");
        Console.WriteLine("       CONNECT FOUR");
        Console.WriteLine("================================");

        while (true)
        {
            board.PrintBoard();

            Console.WriteLine($"Player {currentPlayer}'s turn.");
            Console.Write("Choose a column (1-7): ");

            string input = Console.ReadLine();

            if (!int.TryParse(input, out int column))
            {
                Console.WriteLine("Invalid input. Enter a number.");
                continue;
            }

            column--;

            if (!board.TryDropPiece(column, currentPlayer, out int row))
            {
                Console.WriteLine("Invalid move! Try another column.");
                continue;
            }

            if (board.IsWinningMove(row, column, currentPlayer))
            {
                board.PrintBoard();

                Console.WriteLine(
                    $"Congratulations! Player {currentPlayer} wins!");

                break;
            }

            if (board.IsDraw())
            {
                board.PrintBoard();

                Console.WriteLine("The game is a draw!");
                break;
            }

            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
        }

        Console.WriteLine("Game Over!");
    }
}