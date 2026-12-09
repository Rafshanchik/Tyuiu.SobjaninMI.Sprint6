using Tyuiu.SobjaninMI.Sprint6.Task2.V2.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task2.V2.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void TabulateRangeInclusive()
    {
        DataService service = new DataService();
        double[] values = service.GetMassFunction(-5, 5);

        Assert.AreEqual(11, values.Length);
        Assert.AreEqual(6.49, values[0], 0.000001);
        Assert.AreEqual(4, values[5], 0.000001);
        Assert.AreEqual(-6.5, values[10], 0.000001);
    }

    [TestMethod]
    public void ReturnZeroForZeroDenominator()
    {
        DataService service = new DataService();

        Assert.AreEqual(0, service.Calculate(-1.0 / 6), 0.000001);
    }
}
