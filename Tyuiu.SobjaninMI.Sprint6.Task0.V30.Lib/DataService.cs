using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SobjaninMI.Sprint6.Task0.V30.Lib;

public class DataService : ISprint6Task0V30
{
    public double Calculate(int x)
    {
        return Math.Round(x * Math.Sqrt(x + 3.0), 3);
    }
}
