namespace Tyuiu.SobjaninMI.Sprint6.Task5.V13;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain_SMI());
    }
}
