using Tyuiu.SobjaninMI.Sprint6.Task1.V9.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task1.V9.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void TabulateRangeInclusive()
    {
        DataService service = new DataService();
        double[] values = service.GetMassFunction(-5, 5);

        Assert.AreEqual(11, values.Length);
        Assert.AreEqual(-19.62, values[0], 0.000001);
        Assert.AreEqual(-5, values[5], 0.000001);
        Assert.AreEqual(225.11, values[10], 0.000001);
    }

    [TestMethod]
    public void ReturnZeroForZeroDenominator()
    {
        DataService service = new DataService();

        Assert.AreEqual(0, service.Calculate(-Math.PI / 2), 0.000001);
    }
}
