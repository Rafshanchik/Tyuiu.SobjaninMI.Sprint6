using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SobjaninMI.Sprint6.Task2.V2.Lib;

public class DataService : ISprint6Task2V2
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
        double denominator = 3 * x + 0.5;
        if (denominator == 0)
        {
            return 0;
        }

        return Math.Sin(x) + 2 / denominator - 2 * Math.Cos(x) * 2 * x;
    }
}
