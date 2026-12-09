using Tyuiu.SobjaninMI.Sprint6.Task6.V30.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task6.V30;

public partial class FormMain_SMI : Form
{
    public FormMain_SMI()
    {
        InitializeComponent();
    }

    private void buttonOpen_SMI_Click(object? sender, EventArgs e)
    {
        if (openFileDialogInput_SMI.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        LoadFile(openFileDialogInput_SMI.FileName);
    }

    private void LoadFile(string path)
    {
        try
        {
            string text = File.ReadAllText(path);
            textBoxIn_SMI.Text = text;
            textBoxPath_SMI.Text = path;
            textBoxOut_SMI.Clear();
            buttonExecute_SMI.Enabled = true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void buttonExecute_SMI_Click(object? sender, EventArgs e)
    {
        DataService service = new DataService();
        textBoxOut_SMI.Text = service.CollectWords(textBoxIn_SMI.Text);
    }

    private void buttonHelp_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Task 6 выполнил студент группы СМАРТб-26-1 Собянин Михаил Игоревич.",
            "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
