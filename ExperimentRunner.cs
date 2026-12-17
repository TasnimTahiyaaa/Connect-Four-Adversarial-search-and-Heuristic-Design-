
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Globalization;

public class ExperimentRunner
{
    private const int GamesPerMatchup = 100;
    private const int SearchDepth = 4;

    private readonly HeuristicType[] heuristics =
    {
        HeuristicType.H1,
        HeuristicType.H2,
        HeuristicType.H3,
        HeuristicType.H4
    };

    private class MatchResult
    {
        public HeuristicType HeuristicA;
        public HeuristicType HeuristicB;

        public int WinsA;
        public int WinsB;
        public int Draws;

        public double TotalTimeA;
        public double TotalTimeB;

        public int MovesA;
        public int MovesB;
    }

    private class GameResult
    {
        public char Winner;

        public double TotalTimeA;
        public double TotalTimeB;

        public int MovesA;
        public int MovesB;
    }

    private GameResult PlaySingleGame(HeuristicType heuristicA, HeuristicType heuristicB, bool aStarts)
    {
        Board board = new Board();

        MinimaxAI aiA = new MinimaxAI();
        MinimaxAI aiB = new MinimaxAI();

        char pieceA = aStarts ? 'X' : 'O';
        char currentPlayer = 'X';

        GameResult result = new GameResult();

        while (true)
        {
            bool isAI_A = currentPlayer == pieceA;

            MinimaxAI currentAI = isAI_A ? aiA : aiB;

            HeuristicType currentHeuristic = isAI_A ? heuristicA : heuristicB;

            char opponentPiece = currentPlayer == 'X' ? 'O' : 'X';

            Stopwatch stopwatch = Stopwatch.StartNew();

            int column = currentAI.ChooseMove(board, currentPlayer, opponentPiece, SearchDepth, currentHeuristic);

            stopwatch.Stop();

            if (column == -1)
            {
                result.Winner = 'D';
                break;
            }

            if (!board.TryDropPiece(column, currentPlayer, out int row))
            {
                throw new InvalidOperationException("AI selected an invalid move.");
            }

            if (isAI_A)
            {
                result.TotalTimeA += stopwatch.Elapsed.TotalMilliseconds;

                result.MovesA++;
            }
            else
            {
                result.TotalTimeB += stopwatch.Elapsed.TotalMilliseconds;

                result.MovesB++;
            }

            if (board.IsWinningMove(row, column, currentPlayer))
            {
                result.Winner = isAI_A ? 'A' : 'B';
                break;
            }

            if (board.IsDraw())
            {
                result.Winner = 'D';
                break;
            }

            currentPlayer = currentPlayer == 'X' ? 'O' : 'X';
        }

        return result;
    }

    private List<MatchResult> RunTournament()
    {
        List<MatchResult> results = new List<MatchResult>();

        int completedGames = 0;

        int totalMatchups = heuristics.Length * (heuristics.Length - 1) / 2;

        int totalGames = GamesPerMatchup * totalMatchups;

        for (int i = 0; i < heuristics.Length; i++)
        {
            for (int j = i + 1; j < heuristics.Length; j++)
            {
                MatchResult match = new MatchResult();
                Console.WriteLine($"\nStarting matchup: {heuristics[i]} vs {heuristics[j]}");

                match.HeuristicA = heuristics[i];
                match.HeuristicB = heuristics[j];

                for (int game = 0; game < GamesPerMatchup; game++)
                {
                    bool aStarts = game % 2 == 0;

                    GameResult gameResult = PlaySingleGame(match.HeuristicA, match.HeuristicB, aStarts);

                    if (gameResult.Winner == 'A')
                    {
                        match.WinsA++;
                    }
                    else if (gameResult.Winner == 'B')
                    {
                        match.WinsB++;
                    }
                    else
                    {
                        match.Draws++;
                    }

                    match.TotalTimeA += gameResult.TotalTimeA;
                    match.TotalTimeB += gameResult.TotalTimeB;

                    match.MovesA += gameResult.MovesA;
                    match.MovesB += gameResult.MovesB;

                    completedGames++;

                    if (completedGames % 10 == 0 || completedGames == totalGames)
                    {
                        Console.WriteLine(
                            $"Tournament progress: {completedGames}/{totalGames} games completed.");
                    }
                }

                results.Add(match);
            }
        }

        return results;
    }

    private void DisplayResults(List<MatchResult> results)
    {
        Console.WriteLine("\n========================================");

        Console.WriteLine("       TOURNAMENT RESULTS");

        Console.WriteLine("========================================");

        foreach (MatchResult match in results)
        {
            double averageTimeA = match.MovesA > 0 ? match.TotalTimeA / match.MovesA : 0;

            double averageTimeB = match.MovesB > 0 ? match.TotalTimeB / match.MovesB : 0;

            Console.WriteLine($"\n{match.HeuristicA} vs {match.HeuristicB}");

            Console.WriteLine($"Wins ({match.HeuristicA}): {match.WinsA}");

            Console.WriteLine($"Wins ({match.HeuristicB}): {match.WinsB}");

            Console.WriteLine($"Draws: {match.Draws}");

            Console.WriteLine($"Average time ({match.HeuristicA}): {averageTimeA:F4} ms");

            Console.WriteLine($"Average time ({match.HeuristicB}): {averageTimeB:F4} ms");

            Console.WriteLine($"Total moves ({match.HeuristicA}): {match.MovesA}");

            Console.WriteLine($"Total moves ({match.HeuristicB}): {match.MovesB}");
        }
    }

    private void SaveResultsToCSV(List<MatchResult> results)
    {
        string filePath = "ConnectFour_Experiment_Results.csv";

        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.WriteLine("Matchup,Heuristic A Wins,Heuristic B Wins,Draws," + "Heuristic A Average Time (ms),Heuristic B Average Time (ms)," + "Heuristic A Total Moves,Heuristic B Total Moves");

            foreach (MatchResult match in results)
            {
                double averageTimeA = match.MovesA > 0 ? match.TotalTimeA / match.MovesA : 0;

                double averageTimeB = match.MovesB > 0 ? match.TotalTimeB / match.MovesB : 0;

                string row =
                    $"{match.HeuristicA} vs {match.HeuristicB}," +
                    $"{match.WinsA}," +
                    $"{match.WinsB}," +
                    $"{match.Draws}," +
                    $"{averageTimeA.ToString("F4", CultureInfo.InvariantCulture)}," +
                    $"{averageTimeB.ToString("F4", CultureInfo.InvariantCulture)}," +
                    $"{match.MovesA}," +
                    $"{match.MovesB}";

                writer.WriteLine(row);
            }

        }

        Console.WriteLine($"\nResults saved to: {Path.GetFullPath(filePath)}");
    }

    public void RunExperiments()
    {
        Console.WriteLine("\nStarting Connect Four AI Tournament...");
        int totalMatchups = heuristics.Length * (heuristics.Length - 1) / 2;

        int totalGames = GamesPerMatchup * totalMatchups;

        Console.WriteLine($"Total matchups: {totalMatchups}");
        Console.WriteLine($"Games per matchup: {GamesPerMatchup}");
        Console.WriteLine($"Total games: {totalGames}");
        Console.WriteLine($"Search depth: {SearchDepth}");

        List<MatchResult> results = RunTournament();

        DisplayResults(results);

        SaveResultsToCSV(results);

        Console.WriteLine("\nExperiment completed!");
    }
}
