using Tyuiu.SobjaninMI.Sprint6.Task5.V13.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task5.V13;

public partial class FormMain_SMI : Form
{
    private double[] numbers = [];
    private double[]? valuesBelowTen;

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
            DataService service = new DataService();
            double[] loadedNumbers = service.ReadNumbers(path);

            dataGridViewInput_SMI.Rows.Clear();
            for (int i = 0; i < loadedNumbers.Length; i++)
            {
                dataGridViewInput_SMI.Rows.Add(i + 1, loadedNumbers[i].ToString("F3"));
            }

            numbers = loadedNumbers;
            textBoxPath_SMI.Text = path;
            dataGridViewResult_SMI.Rows.Clear();
            valuesBelowTen = null;
            buttonExecute_SMI.Enabled = true;
            panelChart_SMI.Invalidate();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void buttonExecute_SMI_Click(object? sender, EventArgs e)
    {
        DataService service = new DataService();
        valuesBelowTen = service.GetValuesBelowTen(numbers);

        dataGridViewResult_SMI.Rows.Clear();
        for (int i = 0; i < valuesBelowTen.Length; i++)
        {
            dataGridViewResult_SMI.Rows.Add(i + 1, valuesBelowTen[i].ToString("F3"));
        }

        panelChart_SMI.Invalidate();
    }

    private void panelChart_SMI_Paint(object? sender, PaintEventArgs e)
    {
        if (valuesBelowTen == null || valuesBelowTen.Length == 0)
        {
            string message = "Чисел меньше 10 нет.";
            if (valuesBelowTen == null)
            {
                message = textBoxPath_SMI.TextLength == 0
                    ? "Откройте файл с числами."
                    : "Нажмите «Выполнить», чтобы отобрать числа.";
            }

            e.Graphics.DrawString(message, Font, Brushes.DimGray, 12, 12);
            return;
        }

        Graphics graphics = e.Graphics;
        int left = 58;
        int right = panelChart_SMI.ClientSize.Width - 15;
        int top = 16;
        int bottom = panelChart_SMI.ClientSize.Height - 26;
        double minimum = Math.Min(0, valuesBelowTen.Min());
        double maximum = Math.Max(0, valuesBelowTen.Max());
        double scale = Math.Max(Math.Abs(minimum), maximum);
        if (scale == 0)
        {
            scale = 1;
        }

        double lowerBound = minimum / scale;
        double upperBound = maximum / scale;
        double range = upperBound - lowerBound;
        if (range == 0)
        {
            range = 1;
        }

        float zero = top + (float)(upperBound / range * (bottom - top));
        float spacing = (right - left) / (float)valuesBelowTen.Length;
        float width = Math.Max(1, spacing * 0.65F);
        graphics.DrawLine(Pens.Gray, left, zero, right, zero);
        graphics.DrawLine(Pens.Gray, left, top, left, bottom);
        for (int tick = 0; tick <= 4; tick++)
        {
            int y = top + (bottom - top) * tick / 4;
            double label = (upperBound - range * tick / 4) * scale;
            graphics.DrawLine(Pens.Gainsboro, left, y, right, y);
            graphics.DrawString(Math.Round(label, 3).ToString("G5"), Font, Brushes.DimGray, 0, y - 7);
        }

        for (int i = 0; i < valuesBelowTen.Length; i++)
        {
            float x = left + i * spacing + (spacing - width) / 2;
            float y = zero - (float)(valuesBelowTen[i] / scale / range * (bottom - top));
            graphics.FillRectangle(Brushes.ForestGreen, x, Math.Min(y, zero), width, Math.Max(1, Math.Abs(y - zero)));
            if (spacing >= 22)
            {
                graphics.DrawString((i + 1).ToString(), Font, Brushes.DimGray, x, bottom + 4);
            }
        }
    }

    private void buttonHelp_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Task 5 выполнил студент группы СМАРТб-26-1 Собянин Михаил Игоревич.",
            "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
