
using System.Threading;
using System;

class Program
{
    static int[] humanWins = new int[4];
    static int[] aiWins = new int[4];
    static int[] draws = new int[4];
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("       CONNECT FOUR");
            Console.WriteLine("================================");

            Console.WriteLine();
            Console.WriteLine("Select an Option:");
            Console.WriteLine("1. Human vs Human");
            Console.WriteLine("2. Human vs AI");
            Console.WriteLine("3. AI vs AI");
            Console.WriteLine("4. Run AI Heuristic Experiments");
            Console.WriteLine("5. Exit");

            int choice;

            while (true)
            {
                Console.Write("\nEnter your choice (1-5): ");

                if (int.TryParse(Console.ReadLine(), out choice)
                    && choice >= 1 && choice <= 5)
                {
                    break;
                }

                Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
            }

            if (choice == 5)
            {
                Console.WriteLine("\nThank you for playing Connect Four!");
                break;
            }
            else if (choice == 4)
            {
                ExperimentRunner experiment = new ExperimentRunner();

                experiment.RunExperiments();
            }
            else if (choice == 2)
            {
                HeuristicType selectedHeuristic = SelectHeuristic();

                char result = PlayGame(2, selectedHeuristic);

                int index = (int)selectedHeuristic;

                if (result == 'X')
                {
                    humanWins[index]++;
                }
                else if (result == 'O')
                {
                    aiWins[index]++;
                }
                else
                {
                    draws[index]++;
                }

                DisplayHumanVsAIResults();
            }
            else
            {
                PlayGame(choice, HeuristicType.H4);
            }

            Console.WriteLine("\nPress Enter to return to the main menu...");
            Console.ReadLine();
        }
    }


    static char PlayGame(int mode, HeuristicType selectedHeuristic)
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
                return 'D';
            }

            char opponentPiece = currentPlayer == 'X' ? 'O' : 'X';

            bool isAI = mode == 3 || (mode == 2 && currentPlayer == 'O');

            int column;

            if (isAI)
            {
                MinimaxAI currentAI = currentPlayer == 'X' ? aiX : aiO;

                Console.WriteLine($"AI Player {currentPlayer} is thinking...");

                if (mode == 3)
                {
                    Thread.Sleep(1000);
                }

                HeuristicType currentHeuristic = mode == 2 ? selectedHeuristic : HeuristicType.H4;

                column = currentAI.ChooseMove(board, currentPlayer, opponentPiece, searchDepth, currentHeuristic);
                if (column == -1)
                {
                    Console.WriteLine("The game is a draw!");
                    return 'D';
                }

                Console.WriteLine($"AI Player {currentPlayer} chooses column {column + 1}.");
            }
            else
            {
                Console.WriteLine($"Player {currentPlayer}'s turn.");

                Console.Write("Choose a column (1-7): ");

                string input = Console.ReadLine();

                if (!int.TryParse(input, out int userColumn))
                {
                    Console.WriteLine("Invalid input. Enter a number.");
                    continue;
                }

                column = userColumn - 1;
            }


            if (!board.TryDropPiece(column, currentPlayer, out int row))
            {
                Console.WriteLine("Invalid move! Try another column.");
                continue;
            }


            if (board.IsWinningMove(row, column, currentPlayer))
            {
                board.PrintBoard();

                if (mode == 2)
                {
                    if (currentPlayer == 'X')
                    {
                        Console.WriteLine("Human wins!");
                    }
                    else
                    {
                        Console.WriteLine($"AI using {selectedHeuristic} wins!");
                    }
                }
                else
                {
                    Console.WriteLine($"Player {currentPlayer} wins!");
                }

                return currentPlayer;
            }


            if (board.IsDraw())
            {
                board.PrintBoard();

                Console.WriteLine("The game is a draw!");

                return 'D';
            }


            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
        }

        Console.WriteLine("\nGame Over!");
        return 'D';
    }

    static HeuristicType SelectHeuristic()
    {
        Console.WriteLine("\nSelect AI Heuristic:");
        Console.WriteLine("1. H1 - Center Preference");
        Console.WriteLine("2. H2 - Basic Pattern Evaluation");
        Console.WriteLine("3. H3 - Gravity-Aware Evaluation");
        Console.WriteLine("4. H4 - Combined Heuristic");

        int choice;

        while (true)
        {
            Console.Write("\nChoose heuristic (1-4): ");

            if (int.TryParse(Console.ReadLine(), out choice) && choice >= 1 && choice <= 4)
            {
                return (HeuristicType)(choice - 1);
            }

            Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
        }
    }

    static void DisplayHumanVsAIResults()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("       HUMAN VS AI RESULTS");
        Console.WriteLine("========================================");

        for (int i = 0; i < 4; i++)
        {
            HeuristicType heuristic = (HeuristicType)i;

            Console.WriteLine($"\nAgainst {heuristic}:");
            Console.WriteLine($"Human Wins: {humanWins[i]}");
            Console.WriteLine($"AI Wins: {aiWins[i]}");
            Console.WriteLine($"Draws: {draws[i]}");

            int totalGames = humanWins[i] + aiWins[i] + draws[i];

            Console.WriteLine($"Total Games: {totalGames}");
        }

        Console.WriteLine("\n========================================");
    }
}
