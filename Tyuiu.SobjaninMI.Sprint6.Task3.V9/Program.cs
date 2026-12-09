namespace Tyuiu.SobjaninMI.Sprint6.Task3.V9;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain_SMI());
    }
}
