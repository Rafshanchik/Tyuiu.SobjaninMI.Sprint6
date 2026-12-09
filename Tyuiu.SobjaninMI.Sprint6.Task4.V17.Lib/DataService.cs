using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SobjaninMI.Sprint6.Task4.V17.Lib;

public class DataService : ISprint6Task4V17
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
        double denominator = x + 1.7;
        if (denominator == 0)
        {
            return 0;
        }

        return Math.Sin(x) / denominator - Math.Cos(x) * 4 * x - 6;
    }
}
