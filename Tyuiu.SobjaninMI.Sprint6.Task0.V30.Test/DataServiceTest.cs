using Tyuiu.SobjaninMI.Sprint6.Task0.V30.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task0.V30.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void CalculateForThree()
    {
        DataService service = new DataService();

        Assert.AreEqual(7.348, service.Calculate(3), 0.000001);
        Assert.AreEqual(0, service.Calculate(-3), 0.000001);
    }
}
