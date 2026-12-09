using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SobjaninMI.Sprint6.Task3.V9.Lib;

public class DataService : ISprint6Task3V9
{
    public int[,] Calculate(int[,] matrix)
    {
        const int column = 4;
        int rows = matrix.GetLength(0);
        int[,] result = (int[,])matrix.Clone();
        int[] values = new int[rows];

        for (int row = 0; row < rows; row++)
        {
            values[row] = matrix[row, column];
        }

        Array.Sort(values);
        for (int row = 0; row < rows; row++)
        {
            result[row, column] = values[row];
        }

        return result;
    }
}
