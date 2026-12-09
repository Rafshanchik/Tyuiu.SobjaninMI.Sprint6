namespace Tyuiu.SobjaninMI.Sprint6.Task1.V9;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain_SMI());
    }
}
