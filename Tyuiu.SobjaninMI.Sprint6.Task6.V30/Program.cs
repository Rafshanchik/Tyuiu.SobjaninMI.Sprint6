namespace Tyuiu.SobjaninMI.Sprint6.Task6.V30;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain_SMI());
    }
}
