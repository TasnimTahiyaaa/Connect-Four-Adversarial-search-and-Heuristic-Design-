
using System;
using System.Collections.Generic;

public enum HeuristicType
{
    H1,
    H2,
    H3,
    H4
}
public class MinimaxAI
{
    private static readonly Random random = new Random();
    private int EvaluateBoard(Board board, char aiPiece, char opponentPiece, HeuristicType heuristic)
    {
        switch(heuristic)
        {
            case HeuristicType.H1:
                return EvaluateBoardH1(board, aiPiece, opponentPiece);

            case HeuristicType.H2:
                return EvaluateBoardH2(board, aiPiece, opponentPiece);

            case HeuristicType.H3:
                return EvaluateBoardH3(board, aiPiece, opponentPiece);

            case HeuristicType.H4:
                return EvaluateBoardH4(board, aiPiece, opponentPiece);

            default:
                throw new ArgumentException("Unknown heuristic.");
        }
    }

    private bool IsPlayableCell(Board board, int row, int col)
    {
        if (board.GetCell(row, col) != ' ')
        {
            return false;
        }

        if (row == Board.Rows - 1)
        {
            return true;
        }

        return board.GetCell(row + 1, col) != ' ';
    }

    private int EvaluateBoardH1(Board board, char aiPiece, char opponentPiece)
    {
        int score = 0;

        int[] centerWeights = { 0, 1, 2, 3, 2, 1, 0 };

        for (int row = 0; row < Board.Rows; row++)
        {
            for (int col = 0; col < Board.Columns; col++)
            {
                char piece = board.GetCell(row, col);

                if (piece == aiPiece)
                {
                    score += centerWeights[col];
                }
                else if (piece == opponentPiece)
                {
                    score -= centerWeights[col];
                }
            }
        }

        return score;
    }

    private int EvaluateBoardH2(Board board, char aiPiece, char opponentPiece)
    {
        int score = 0;

        // Horizontal windows
        for (int row = 0; row < Board.Rows; row++)
        {
            for (int col = 0; col <= Board.Columns - 4; col++)
            {
                score += EvaluateWindow(board.GetCell(row, col), board.GetCell(row, col + 1), board.GetCell(row, col + 2), board.GetCell(row, col + 3), aiPiece, opponentPiece);
            }
        }

        // Vertical windows
        for (int row = 0; row <= Board.Rows - 4; row++)
        {
            for (int col = 0; col < Board.Columns; col++)
            {
                score += EvaluateWindow(board.GetCell(row, col), board.GetCell(row + 1, col), board.GetCell(row + 2, col), board.GetCell(row + 3, col), aiPiece, opponentPiece);
            }
        }

        // Diagonal windows: top-left to bottom-right
        for (int row = 0; row <= Board.Rows - 4; row++)
        {
            for (int col = 0; col <= Board.Columns - 4; col++)
            {
                score += EvaluateWindow(
                    board.GetCell(row, col),
                    board.GetCell(row + 1, col + 1),
                    board.GetCell(row + 2, col + 2),
                    board.GetCell(row + 3, col + 3),
                    aiPiece,
                    opponentPiece);
            }
        }

        // Diagonal windows: bottom-left to top-right
        for (int row = 3; row < Board.Rows; row++)
        {
            for (int col = 0; col <= Board.Columns - 4; col++)
            {
                score += EvaluateWindow(
                    board.GetCell(row, col),
                    board.GetCell(row - 1, col + 1),
                    board.GetCell(row - 2, col + 2),
                    board.GetCell(row - 3, col + 3),
                    aiPiece,
                    opponentPiece);
            }
        }
        return score;
    }

    private int EvaluateBoardH3(
    Board board,
    char aiPiece,
    char opponentPiece)
    {
        int score = 0;

        // Horizontal windows
        for (int row = 0; row < Board.Rows; row++)
        {
            for (int col = 0; col <= Board.Columns - 4; col++)
            {
                score += EvaluateWindowH3(
                    board,
                    row, col,
                    row, col + 1,
                    row, col + 2,
                    row, col + 3,
                    aiPiece,
                    opponentPiece);
            }
        }

        // Vertical windows
        for (int row = 0; row <= Board.Rows - 4; row++)
        {
            for (int col = 0; col < Board.Columns; col++)
            {
                score += EvaluateWindowH3(
                    board,
                    row, col,
                    row + 1, col,
                    row + 2, col,
                    row + 3, col,
                    aiPiece,
                    opponentPiece);
            }
        }

        // Diagonal: top-left to bottom-right
        for (int row = 0; row <= Board.Rows - 4; row++)
        {
            for (int col = 0; col <= Board.Columns - 4; col++)
            {
                score += EvaluateWindowH3(
                    board,
                    row, col,
                    row + 1, col + 1,
                    row + 2, col + 2,
                    row + 3, col + 3,
                    aiPiece,
                    opponentPiece);
            }
        }


        // Diagonal: bottom-left to top-right
        for (int row = 3; row < Board.Rows; row++)
        {
            for (int col = 0; col <= Board.Columns - 4; col++)
            {
                score += EvaluateWindowH3(
                    board,
                    row, col,
                    row - 1, col + 1,
                    row - 2, col + 2,
                    row - 3, col + 3,
                    aiPiece,
                    opponentPiece);
            }
        }

        return score;
    }

    private int EvaluateBoardH4(
    Board board,
    char aiPiece,
    char opponentPiece)
    {
        // Evaluate center preference
        int centerScore = EvaluateBoardH1(
            board, aiPiece, opponentPiece);

        // Evaluate gravity-aware patterns
        int patternScore = EvaluateBoardH3(
            board, aiPiece, opponentPiece);

        // Combine both scores using weights
        int finalScore = patternScore + (centerScore * 3);

        return finalScore;
    }

    private int EvaluateWindow(
    char cell1,
    char cell2,
    char cell3,
    char cell4,
    char aiPiece,
    char opponentPiece)
    {
        char[] window = { cell1, cell2, cell3, cell4 };

        int aiCount = 0;
        int opponentCount = 0;
        int emptyCount = 0;

        foreach (char cell in window)
        {
            if (cell == aiPiece)
            {
                aiCount++;
            }
            else if (cell == opponentPiece)
            {
                opponentCount++;
            }
            else
            {
                emptyCount++;
            }
        }

        // Ignore windows containing both players
        if (aiCount > 0 && opponentCount > 0)
        {
            return 0;
        }

        // AI patterns
        if (aiCount == 3 && emptyCount == 1)
        {
            return 100;
        }

        if (aiCount == 2 && emptyCount == 2)
        {
            return 10;
        }

        if (aiCount == 1 && emptyCount == 3)
        {
            return 1;
        }

        // Opponent patterns
        if (opponentCount == 3 && emptyCount == 1)
        {
            return -120;
        }

        if (opponentCount == 2 && emptyCount == 2)
        {
            return -12;
        }

        if (opponentCount == 1 && emptyCount == 3)
        {
            return -1;
        }

        return 0;
    }

    private int EvaluateWindowH3(
    Board board,
    int row1, int col1,
    int row2, int col2,
    int row3, int col3,
    int row4, int col4,
    char aiPiece,
    char opponentPiece)
    {
        char[] window =
        {
        board.GetCell(row1, col1),
        board.GetCell(row2, col2),
        board.GetCell(row3, col3),
        board.GetCell(row4, col4)
    };

        int aiCount = 0;
        int opponentCount = 0;
        int emptyCount = 0;
        int playableEmptyCount = 0;

        int[] rows = { row1, row2, row3, row4 };
        int[] cols = { col1, col2, col3, col4 };

        for (int i = 0; i < 4; i++)
        {
            if (window[i] == aiPiece)
            {
                aiCount++;
            }
            else if (window[i] == opponentPiece)
            {
                opponentCount++;
            }
            else
            {
                emptyCount++;

                if (IsPlayableCell(board, rows[i], cols[i]))
                {
                    playableEmptyCount++;
                }
            }
        }

        // Ignore windows containing both players
        if (aiCount > 0 && opponentCount > 0)
        {
            return 0;
        }

        // AI patterns
        if (aiCount == 3 && emptyCount == 1)
        {
            return playableEmptyCount > 0 ? 150 : 60;
        }

        if (aiCount == 2 && emptyCount == 2)
        {
            return playableEmptyCount > 0 ? 15 : 5;
        }

        if (aiCount == 1 && emptyCount == 3)
        {
            return 1;
        }

        // Opponent patterns
        if (opponentCount == 3 && emptyCount == 1)
        {
            return playableEmptyCount > 0 ? -200 : -60;
        }

        if (opponentCount == 2 && emptyCount == 2)
        {
            return playableEmptyCount > 0 ? -20 : -6;
        }

        if (opponentCount == 1 && emptyCount == 3)
        {
            return -1;
        }

        return 0;
    }

    // STEP 2: Order moves from center to edges
    private List<int> GetOrderedMoves(Board board)
    {
        List<int> validMoves = board.GetValidMoves();

        int[] preferredOrder = { 3, 2, 4, 1, 5, 0, 6 };

        List<int> orderedMoves = new List<int>();

        foreach (int col in preferredOrder)
        {
            if (validMoves.Contains(col))
            {
                orderedMoves.Add(col);
            }
        }

        return orderedMoves;
    }


    // STEP 3: Minimax with Alpha-Beta Pruning
    private int Minimax(
    Board board,
    int depth,
    bool maximizingPlayer,
    char aiPiece,
    char opponentPiece,
    HeuristicType heuristic,
    int alpha,
    int beta)
    {
        // Stop searching when depth reaches zero
        if (depth == 0)
        {
            return EvaluateBoard(
                board,
                aiPiece,
                opponentPiece,
                heuristic);
        }

        List<int> validMoves = GetOrderedMoves(board);

        // No available moves means draw
        if (validMoves.Count == 0)
        {
            return 0;
        }


        // MAXIMIZING PLAYER: AI's turn
        if (maximizingPlayer)
        {
            int bestScore = int.MinValue;

            foreach (int col in validMoves)
            {
                if (!board.TryDropPiece(col, aiPiece, out int row))
                {
                    continue;
                }

                int score;

                if (board.IsWinningMove(row, col, aiPiece))
                {
                    score = 100000 + depth;
                }
                else if (board.IsDraw())
                {
                    score = 0;
                }
                else
                {
                    score = Minimax(
                        board,
                        depth - 1,
                        false,
                        aiPiece,
                        opponentPiece,
                        heuristic,
                        alpha,
                        beta);
                }

                board.UndoMove(col);

                bestScore = Math.Max(bestScore, score);

                alpha = Math.Max(alpha, bestScore);

                // Alpha-Beta pruning
                if (beta <= alpha)
                {
                    break;
                }
            }

            return bestScore;
        }


        // MINIMIZING PLAYER: Opponent's turn

        int worstScore = int.MaxValue;

        foreach (int col in validMoves)
        {
            if (!board.TryDropPiece(col, opponentPiece, out int row))
            {
                continue;
            }

            int score;

            if (board.IsWinningMove(row, col, opponentPiece))
            {
                score = -100000 - depth;
            }
            else if (board.IsDraw())
            {
                score = 0;
            }
            else
            {
                score = Minimax(
                    board,
                    depth - 1,
                    true,
                    aiPiece,
                    opponentPiece,
                    heuristic,
                    alpha,
                    beta);
            }

            board.UndoMove(col);

            worstScore = Math.Min(worstScore, score);

            beta = Math.Min(beta, worstScore);

            // Alpha-Beta pruning
            if (beta <= alpha)
            {
                break;
            }
        }

        return worstScore;
    }


    // STEP 4: Choose the best column for the AI
    public int ChooseMove(
    Board board,
    char aiPiece,
    char opponentPiece,
    int searchDepth,
    HeuristicType heuristic = HeuristicType.H1)
    {
        if (searchDepth < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(searchDepth),
                "Search depth must be at least 1.");
        }

        List<int> validMoves = GetOrderedMoves(board);

        if (validMoves.Count == 0)
        {
            return -1;
        }

        int bestScore = int.MinValue;

        List<int> bestMoves = new List<int>();

        foreach (int col in validMoves)
        {
            if (!board.TryDropPiece(col, aiPiece, out int row))
            {
                continue;
            }

            int score;

            if (board.IsWinningMove(row, col, aiPiece))
            {
                score = 100000 + searchDepth;
            }
            else if (board.IsDraw())
            {
                score = 0;
            }
            else
            {
                score = Minimax(
                    board,
                    searchDepth - 1,
                    false,
                    aiPiece,
                    opponentPiece,
                    heuristic,
                    int.MinValue,
                    int.MaxValue);
            }

            board.UndoMove(col);

            if (score > bestScore)
            {
                bestScore = score;

                bestMoves.Clear();

                bestMoves.Add(col);
            }
            else if (score == bestScore)
            {
                bestMoves.Add(col);
            }
        }

        return bestMoves[random.Next(bestMoves.Count)];
    }
}
