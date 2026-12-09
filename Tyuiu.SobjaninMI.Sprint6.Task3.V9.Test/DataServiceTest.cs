using Tyuiu.SobjaninMI.Sprint6.Task3.V9.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task3.V9.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void SortOnlyFifthColumn()
    {
        int[,] source =
        {
            { -14, 25, 26, 18, 17 },
            { 28, 10, 6, -2, 4 },
            { 30, 25, -3, 11, -10 },
            { 11, 32, -5, -20, 25 },
            { 2, -18, 11, 8, -20 }
        };
        DataService service = new DataService();
        int[,] result = service.Calculate(source);

        int[] expected = [-20, -10, 4, 17, 25];
        for (int row = 0; row < 5; row++)
        {
            Assert.AreEqual(expected[row], result[row, 4]);
            for (int column = 0; column < 4; column++)
            {
                Assert.AreEqual(source[row, column], result[row, column]);
            }
        }

        Assert.AreEqual(17, source[0, 4]);
    }
}
