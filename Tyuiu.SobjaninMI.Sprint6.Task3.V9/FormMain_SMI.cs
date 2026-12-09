using Tyuiu.SobjaninMI.Sprint6.Task3.V9.Lib;

namespace Tyuiu.SobjaninMI.Sprint6.Task3.V9;

public partial class FormMain_SMI : Form
{
    private readonly int[,] source =
    {
        { -14, 25, 26, 18, 17 },
        { 28, 10, 6, -2, 4 },
        { 30, 25, -3, 11, -10 },
        { 11, 32, -5, -20, 25 },
        { 2, -18, 11, 8, -20 }
    };

    public FormMain_SMI()
    {
        InitializeComponent();
        ShowMatrix(dataGridViewInput_SMI, source);
    }

    private void buttonExecute_SMI_Click(object? sender, EventArgs e)
    {
        DataService service = new DataService();
        int[,] result = service.Calculate(source);
        ShowMatrix(dataGridViewResult_SMI, result);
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
        MessageBox.Show(this, "Task 3 выполнил студент группы СМАРТб-26-1 Собянин Михаил Игоревич.",
            "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
