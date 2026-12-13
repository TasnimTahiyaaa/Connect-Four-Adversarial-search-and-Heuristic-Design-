
using System;
using System.Collections.Generic;

public class MinimaxAI
{
    // Random generator for choosing between equally good moves
    private readonly Random random = new Random();


    // STEP 1: Evaluate the board using center preference
    private int EvaluateBoard(
        Board board,
        char aiPiece,
        char opponentPiece)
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
        int alpha,
        int beta)
    {
        // Stop searching when depth reaches zero
        if (depth == 0)
        {
            return EvaluateBoard(board, aiPiece, opponentPiece);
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
        int searchDepth)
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
