using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SobjaninMI.Sprint6.Task5.V13.Lib;

public class DataService : ISprint6Task5V13
{
    public double[] LoadFromDataFile(string path)
    {
        double[] numbers = ReadNumbers(path);
        return GetValuesBelowTen(numbers);
    }

    public double[] ReadNumbers(string path)
    {
        List<double> numbers = new List<double>();
        char[] separators = [' ', '\t', ';'];

        foreach (string line in File.ReadLines(path))
        {
            foreach (string token in line.Split(separators, StringSplitOptions.RemoveEmptyEntries))
            {
                string normalized = token.Replace(',', '.');
                double value = double.Parse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture);
                if (double.IsFinite(value) == false)
                {
                    throw new FormatException("В файле должны быть конечные числа.");
                }

                numbers.Add(value);
            }
        }

        return numbers.ToArray();
    }

    public double[] GetValuesBelowTen(double[] numbers)
    {
        List<double> result = new List<double>();
        foreach (double number in numbers)
        {
            if (number < 10)
            {
                result.Add(Math.Round(number, 3));
            }
        }

        return result.ToArray();
    }
}
