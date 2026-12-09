using Tyuiu.SobjaninMI.Sprint6.Task4.V17.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task4.V17.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void TabulateRangeInclusive()
    {
        DataService service = new DataService();
        double[] values = service.GetMassFunction(-5, 5);

        Assert.AreEqual(11, values.Length);
        Assert.AreEqual(-0.62, values[0], 0.000001);
        Assert.AreEqual(-6, values[5], 0.000001);
        Assert.AreEqual(-11.82, values[10], 0.000001);
    }

    [TestMethod]
    public void ReturnZeroForZeroDenominator()
    {
        DataService service = new DataService();

        Assert.AreEqual(0, service.Calculate(-1.7), 0.000001);
    }
}
