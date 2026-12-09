using Tyuiu.SobjaninMI.Sprint6.Task2.V2.Lib;
using Tyuiu.SobjaninMI.Sprint6.Common;

namespace Tyuiu.SobjaninMI.Sprint6.Task2.V2;

public partial class FormMain_SMI : Form
{
    private double[] values = [];

    public FormMain_SMI()
    {
        InitializeComponent();
    }

    private void buttonExecute_SMI_Click(object? sender, EventArgs e)
    {
        const int start = -5;
        const int end = 5;
        DataService service = new DataService();
        values = service.GetMassFunction(start, end);

        dataGridViewResult_SMI.Rows.Clear();
        for (int i = 0; i < values.Length; i++)
        {
            int x = start + i;
            dataGridViewResult_SMI.Rows.Add(x, values[i].ToString("F2"));
        }

        panelPlot_SMI.Invalidate();
    }

    private void panelPlot_SMI_Paint(object? sender, PaintEventArgs e)
    {
        FunctionGraph.Draw(e.Graphics, panelPlot_SMI.ClientSize, Font, values);
    }

    private void buttonHelp_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Task 2 выполнил студент группы СМАРТб-26-1 Собянин Михаил Игоревич.",
            "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
