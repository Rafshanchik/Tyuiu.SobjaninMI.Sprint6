using Tyuiu.SobjaninMI.Sprint6.Task7.V29.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task7.V29;

public partial class FormMain_SMI : Form
{
    private int[,]? source;
    private int[,]? result;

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
            int[,] matrix = service.ReadMatrix(path);

            ShowMatrix(dataGridViewIn_SMI, matrix);
            source = matrix;
            result = null;
            textBoxPath_SMI.Text = path;
            dataGridViewOut_SMI.Columns.Clear();
            buttonExecute_SMI.Enabled = true;
            buttonSave_SMI.Enabled = false;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or OverflowException)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void buttonExecute_SMI_Click(object? sender, EventArgs e)
    {
        if (source == null)
        {
            return;
        }

        DataService service = new DataService();
        result = service.ReplaceValues(source);
        ShowMatrix(dataGridViewOut_SMI, result);
        buttonSave_SMI.Enabled = true;
    }

    private void buttonSave_SMI_Click(object? sender, EventArgs e)
    {
        if (result == null || saveFileDialogOutput_SMI.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            DataService service = new DataService();
            service.SaveMatrix(saveFileDialogOutput_SMI.FileName, result);
            MessageBox.Show(this, "Матрица сохранена.", "Сохранение");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, error.Message, "Ошибка сохранения",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void ShowMatrix(DataGridView grid, int[,] matrix)
    {
        grid.Rows.Clear();
        grid.ColumnCount = matrix.GetLength(1);
        for (int column = 0; column < grid.ColumnCount; column++)
        {
            grid.Columns[column].Name = $"columnValue{column + 1}_SMI";
            grid.Columns[column].HeaderText = (column + 1).ToString();
            grid.Columns[column].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            int rowIndex = grid.Rows.Add();
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                grid.Rows[rowIndex].Cells[column].Value = matrix[row, column];
            }
        }
    }

    private void buttonHelp_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Task 7 выполнил студент группы СМАРТб-26-1 Собянин Михаил Игоревич.",
            "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
