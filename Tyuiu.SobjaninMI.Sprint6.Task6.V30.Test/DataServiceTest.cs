using Tyuiu.SobjaninMI.Sprint6.Task6.V30.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task6.V30.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ReadFourthWordOfEachEligibleLine()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "раз два три четыре пять\r\n\r\nкороткая строка\nа  б\tв г д");
            DataService service = new DataService();

            Assert.AreEqual("четыре г", service.CollectTextFromFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
