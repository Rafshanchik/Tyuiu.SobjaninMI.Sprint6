using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SobjaninMI.Sprint6.Task1.V9.Lib;

public class DataService : ISprint6Task1V9
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        double[] values = new double[stopValue - startValue + 1];

        for (int i = 0; i < values.Length; i++)
        {
            int x = startValue + i;
            values[i] = Math.Round(Calculate(x), 2);
        }

        return values;
    }

    public double Calculate(double x)
    {
        double denominator = Math.Sin(x) + 1;
        if (denominator == 0)
        {
            return 0;
        }

        return 2 * x - 4 + (2 * x - 1) / denominator;
    }
}
