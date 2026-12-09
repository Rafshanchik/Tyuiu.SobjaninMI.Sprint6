using System.Text;
using Tyuiu.SobjaninMI.Sprint6.Task4.V17.Lib;
using Tyuiu.SobjaninMI.Sprint6.Common;

namespace Tyuiu.SobjaninMI.Sprint6.Task4.V17;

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

        StringBuilder table = new StringBuilder();
        table.AppendLine($"{"X",4} | {"F(X)",8}");
        for (int i = 0; i < values.Length; i++)
        {
            table.AppendLine($"{start + i,4} | {values[i],8:F2}");
        }

        textBoxResult_SMI.Text = table.ToString();
        panelPlot_SMI.Invalidate();
        buttonSave_SMI.Enabled = true;
    }

    private void buttonSave_SMI_Click(object? sender, EventArgs e)
    {
        if (saveFileDialogOutput_SMI.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(saveFileDialogOutput_SMI.FileName, textBoxResult_SMI.Text);
            MessageBox.Show(this, "Таблица сохранена.", "Сохранение");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, error.Message, "Ошибка сохранения",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void panelPlot_SMI_Paint(object? sender, PaintEventArgs e)
    {
        FunctionGraph.Draw(e.Graphics, panelPlot_SMI.ClientSize, Font, values);
    }

    private void buttonHelp_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Нажмите «Выполнить» для расчёта. «Сохранить» запишет таблицу в текстовый файл.", "Справка");
    }
}
