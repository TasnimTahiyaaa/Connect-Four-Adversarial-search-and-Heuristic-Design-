using System.Threading;
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("================================");
        Console.WriteLine("       CONNECT FOUR");
        Console.WriteLine("================================");

        Console.WriteLine();
        Console.WriteLine("Select Game Mode:");
        Console.WriteLine("1. Human vs Human");
        Console.WriteLine("2. Human vs AI");
        Console.WriteLine("3. AI vs AI");

        int mode;

        while (true)
        {
            Console.Write("\nEnter your choice (1-3): ");

            if (int.TryParse(Console.ReadLine(), out mode)
                && mode >= 1 && mode <= 3)
            {
                break;
            }

            Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
        }

        PlayGame(mode);
    }


    static void PlayGame(int mode)
    {
        Board board = new Board();

        MinimaxAI aiX = new MinimaxAI();
        MinimaxAI aiO = new MinimaxAI();

        char currentPlayer = 'X';

        const int searchDepth = 4;

        while (true)
        {
            board.PrintBoard();

            if (board.IsDraw())
            {
                Console.WriteLine("The game is a draw!");
                break;
            }

            char opponentPiece =
                currentPlayer == 'X' ? 'O' : 'X';

            bool isAI =
                mode == 3 ||
                (mode == 2 && currentPlayer == 'O');

            int column;

            if (isAI)
            {
                MinimaxAI currentAI =
                    currentPlayer == 'X' ? aiX : aiO;

                Console.WriteLine(
                    $"AI Player {currentPlayer} is thinking...");
                
                if (mode == 3)
                {
                    Thread.Sleep(1000);
                }

                column = currentAI.ChooseMove(
                    board,
                    currentPlayer,
                    opponentPiece,
                    searchDepth);

                if (column == -1)
                {
                    Console.WriteLine("The game is a draw!");
                    break;
                }

                Console.WriteLine(
                    $"AI Player {currentPlayer} chooses column {column + 1}.");
            }
            else
            {
                Console.WriteLine(
                    $"Player {currentPlayer}'s turn.");

                Console.Write("Choose a column (1-7): ");

                string input = Console.ReadLine();

                if (!int.TryParse(input, out int userColumn))
                {
                    Console.WriteLine(
                        "Invalid input. Enter a number.");

                    continue;
                }

                column = userColumn - 1;
            }


            if (!board.TryDropPiece(
                column,
                currentPlayer,
                out int row))
            {
                Console.WriteLine(
                    "Invalid move! Try another column.");

                continue;
            }


            if (board.IsWinningMove(
                row,
                column,
                currentPlayer))
            {
                board.PrintBoard();

                Console.WriteLine(
                    $"Player {currentPlayer} wins!");

                break;
            }


            if (board.IsDraw())
            {
                board.PrintBoard();

                Console.WriteLine("The game is a draw!");

                break;
            }


            currentPlayer =
                currentPlayer == 'X' ? 'O' : 'X';
        }

        Console.WriteLine("\nGame Over!");
    }
}
