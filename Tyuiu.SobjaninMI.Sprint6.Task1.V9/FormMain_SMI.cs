using System.Text;
using Tyuiu.SobjaninMI.Sprint6.Task1.V9.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task1.V9;

public partial class FormMain_SMI : Form
{
    public FormMain_SMI()
    {
        InitializeComponent();
    }

    private void buttonExecute_SMI_Click(object? sender, EventArgs e)
    {
        const int start = -5;
        const int end = 5;
        DataService service = new DataService();
        double[] values = service.GetMassFunction(start, end);

        StringBuilder table = new StringBuilder();
        table.AppendLine($"{"X",4} | {"F(X)",8}");
        for (int i = 0; i < values.Length; i++)
        {
            int x = start + i;
            table.AppendLine($"{x,4} | {values[i],8:F2}");
        }

        textBoxResult_SMI.Text = table.ToString();
    }

    private void buttonHelp_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Task 1 выполнил студент группы СМАРТб-26-1 Собянин Михаил Игоревич.",
            "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
