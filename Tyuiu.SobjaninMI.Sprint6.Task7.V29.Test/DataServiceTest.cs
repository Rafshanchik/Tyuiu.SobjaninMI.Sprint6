using Tyuiu.SobjaninMI.Sprint6.Task7.V29.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task7.V29.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ReplaceOnlyValuesInFifthRowAndSave()
    {
        string input = Path.GetTempFileName();
        string output = Path.GetTempFileName();
        try
        {
            File.WriteAllText(input,
                "1;2;3;4\n5;6;7;8\n9;1;2;3\n4;5;6;7\n-6;-5;10;11\n-5;10;0;1");
            DataService service = new DataService();

            int[,] result = service.GetMatrix(input);
            service.SaveMatrix(output, result);
            string[] lines = File.ReadAllLines(output);

            Assert.AreEqual("4;5;6;7", lines[3]);
            Assert.AreEqual("-6;99;99;11", lines[4]);
            Assert.AreEqual("-5;10;0;1", lines[5]);
        }
        finally
        {
            File.Delete(input);
            File.Delete(output);
        }
    }
}
