using System;
using System.Collections.Generic;

public class Board
{
    public const int Rows = 6;
    public const int Columns = 7;

    private char[,] grid;

    public Board()
    {
        grid = new char[Rows, Columns];

        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                grid[row, col] = ' ';
            }
        }
    }

    public char GetCell(int row, int col)
    {
        return grid[row, col];
    }

    public List<int> GetValidMoves()
    {
        List<int> validMoves = new List<int>();

        for (int col = 0; col < Columns; col++)
        {
            if (grid[0, col] == ' ')
            {
                validMoves.Add(col);
            }
        }

        return validMoves;
    }

    public bool TryDropPiece(int col, char piece, out int placedRow)
    {
        placedRow = -1;

        if (col < 0 || col >= Columns)
        {
            return false;
        }

        if (grid[0, col] != ' ')
        {
            return false;
        }

        for (int row = Rows - 1; row >= 0; row--)
        {
            if (grid[row, col] == ' ')
            {
                grid[row, col] = piece;
                placedRow = row;
                return true;
            }
        }

        return false;
    }

    public void UndoMove(int col)
    {
        if (col < 0 || col >= Columns)
        {
            return;
        }

        for (int row = 0; row < Rows; row++)
        {
            if (grid[row, col] != ' ')
            {
                grid[row, col] = ' ';
                return;
            }
        }
    }

    public bool IsWinningMove(int row, int col, char piece)
    {
        int[,] directions =
        {
        { 0, 1 },   // Horizontal
        { 1, 0 },   // Vertical
        { 1, 1 },   // Diagonal
        { 1, -1 }   // Other diagonal
    };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int rowDirection = directions[i, 0];
            int colDirection = directions[i, 1];

            int count = 1;

            count += CountDirection(
                row, col, rowDirection, colDirection, piece);

            count += CountDirection(
                row, col, -rowDirection, -colDirection, piece);

            if (count >= 4)
            {
                return true;
            }
        }

        return false;
    }

    private int CountDirection(
        int row, int col,
        int rowDirection, int colDirection,
        char piece)
    {
        int count = 0;

        int currentRow = row + rowDirection;
        int currentCol = col + colDirection;

        while (
            currentRow >= 0 &&
            currentRow < Rows &&
            currentCol >= 0 &&
            currentCol < Columns &&
            grid[currentRow, currentCol] == piece)
        {
            count++;

            currentRow += rowDirection;
            currentCol += colDirection;
        }

        return count;
    }

    public bool IsDraw()
    {
        return GetValidMoves().Count == 0;
    }

    public void PrintBoard()
    {
        Console.WriteLine();

        Console.Write("   ");

        for (int col = 1; col <= Columns; col++)
        {
            Console.Write($" {col}  ");
        }

        Console.WriteLine();

        for (int row = 0; row < Rows; row++)
        {
            Console.Write($"{row + 1} ");

            for (int col = 0; col < Columns; col++)
            {
                Console.Write($"| {grid[row, col]} ");
            }

            Console.WriteLine("|");
        }

        Console.WriteLine();
    }
}