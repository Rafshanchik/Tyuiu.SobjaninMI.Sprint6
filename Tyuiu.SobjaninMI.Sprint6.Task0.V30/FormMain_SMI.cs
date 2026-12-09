using Tyuiu.SobjaninMI.Sprint6.Task0.V30.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task0.V30;

public partial class FormMain_SMI : Form
{
    public FormMain_SMI()
    {
        InitializeComponent();
    }

    private void buttonExecute_SMI_Click(object? sender, EventArgs e)
    {
        if (int.TryParse(textBoxInputX_SMI.Text, out int x) == false || x < -3)
        {
            MessageBox.Show(this, "Введите целое число X не меньше −3.", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DataService service = new DataService();
        double result = service.Calculate(x);
        textBoxResult_SMI.Text = result.ToString("F3");
    }

    private void buttonHelp_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Task 0 выполнил студент группы СМАРТб-26-1 Собянин Михаил Игоревич.",
            "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
