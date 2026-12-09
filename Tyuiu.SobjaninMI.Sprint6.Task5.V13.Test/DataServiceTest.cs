using Tyuiu.SobjaninMI.Sprint6.Task5.V13.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task5.V13.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ReadAndFilterNumbers()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "12; 9,1236; 10\n-2.1257\t8");
            DataService service = new DataService();

            double[] allNumbers = service.ReadNumbers(path);
            double[] selected = service.LoadFromDataFile(path);

            Assert.AreEqual(5, allNumbers.Length);
            CollectionAssert.AreEqual(new double[] { 9.124, -2.126, 8 }, selected);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
