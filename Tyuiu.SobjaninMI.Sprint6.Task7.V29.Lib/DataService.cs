using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SobjaninMI.Sprint6.Task7.V29.Lib;

public class DataService : ISprint6Task7V29
{
    public int[,] GetMatrix(string path)
    {
        return ReplaceValues(ReadMatrix(path));
    }

    public int[,] ReadMatrix(string path)
    {
        List<int[]> rows = new List<int[]>();
        foreach (string line in File.ReadLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] cells;
            if (line.Contains(';'))
            {
                cells = line.Split(';');
            }
            else if (line.Contains(','))
            {
                cells = line.Split(',');
            }
            else
            {
                cells = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            }

            if (rows.Count > 0 && cells.Length != rows[0].Length)
            {
                throw new FormatException("Во всех строках должно быть одинаковое число столбцов.");
            }

            int[] values = new int[cells.Length];
            for (int column = 0; column < cells.Length; column++)
            {
                values[column] = int.Parse(cells[column], CultureInfo.InvariantCulture);
            }

            rows.Add(values);
        }

        if (rows.Count < 5)
        {
            throw new FormatException("В матрице должно быть не меньше пяти строк.");
        }

        int[,] matrix = new int[rows.Count, rows[0].Length];
        for (int row = 0; row < rows.Count; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                matrix[row, column] = rows[row][column];
            }
        }

        return matrix;
    }

    public int[,] ReplaceValues(int[,] matrix)
    {
        const int row = 4;
        int[,] result = (int[,])matrix.Clone();
        for (int column = 0; column < result.GetLength(1); column++)
        {
            int value = result[row, column];
            if (value >= -5 && value <= 10)
            {
                result[row, column] = 99;
            }
        }

        return result;
    }

    public void SaveMatrix(string path, int[,] matrix)
    {
        using StreamWriter writer = new StreamWriter(path);
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            string[] cells = new string[matrix.GetLength(1)];
            for (int column = 0; column < cells.Length; column++)
            {
                cells[column] = matrix[row, column].ToString(CultureInfo.InvariantCulture);
            }

            writer.WriteLine(string.Join(";", cells));
        }
    }
}
