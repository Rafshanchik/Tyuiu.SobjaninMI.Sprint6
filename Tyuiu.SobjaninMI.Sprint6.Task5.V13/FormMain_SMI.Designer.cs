namespace Tyuiu.SobjaninMI.Sprint6.Task5.V13;

partial class FormMain_SMI
{
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            openFileDialogInput_SMI?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        groupBoxCondition_SMI = new GroupBox();
        labelCondition_SMI = new Label();
        groupBoxFile_SMI = new GroupBox();
        textBoxPath_SMI = new TextBox();
        groupBoxInput_SMI = new GroupBox();
        groupBoxOutput_SMI = new GroupBox();
        groupBoxChart_SMI = new GroupBox();
        dataGridViewInput_SMI = new DataGridView();
        columnInputIndex_SMI = new DataGridViewTextBoxColumn();
        columnInputValue_SMI = new DataGridViewTextBoxColumn();
        dataGridViewResult_SMI = new DataGridView();
        columnResultIndex_SMI = new DataGridViewTextBoxColumn();
        columnResultValue_SMI = new DataGridViewTextBoxColumn();
        panelChart_SMI = new Panel();
        openFileDialogInput_SMI = new OpenFileDialog();
        buttonHelp_SMI = new Button();
        buttonOpen_SMI = new Button();
        buttonExecute_SMI = new Button();
        SuspendLayout();
        groupBoxCondition_SMI.SuspendLayout();
        groupBoxFile_SMI.SuspendLayout();
        groupBoxInput_SMI.SuspendLayout();
        groupBoxOutput_SMI.SuspendLayout();
        groupBoxChart_SMI.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewInput_SMI).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMI).BeginInit();

        // groupBoxCondition_SMI
        groupBoxCondition_SMI.Controls.Add(labelCondition_SMI);
        groupBoxCondition_SMI.Location = new Point(16, 12);
        groupBoxCondition_SMI.Size = new Size(560, 93);
        groupBoxCondition_SMI.TabIndex = 0;
        groupBoxCondition_SMI.Name = "groupBoxCondition_SMI";
        groupBoxCondition_SMI.Text = "Условие";
        groupBoxCondition_SMI.TabStop = false;

        // labelCondition_SMI
        labelCondition_SMI.Location = new Point(12, 24);
        labelCondition_SMI.Size = new Size(533, 56);
        labelCondition_SMI.TabIndex = 0;
        labelCondition_SMI.Name = "labelCondition_SMI";
        labelCondition_SMI.Text = "Прочитать числа из InPutFileTask5V13.txt. Отобрать числа меньше 10 и построить диаграмму. Результат показать с тремя знаками после запятой.";

        // groupBoxFile_SMI
        groupBoxFile_SMI.Controls.Add(textBoxPath_SMI);
        groupBoxFile_SMI.Location = new Point(16, 115);
        groupBoxFile_SMI.Size = new Size(908, 59);
        groupBoxFile_SMI.TabIndex = 1;
        groupBoxFile_SMI.Name = "groupBoxFile_SMI";
        groupBoxFile_SMI.Text = "Входной файл";
        groupBoxFile_SMI.TabStop = false;

        // textBoxPath_SMI
        textBoxPath_SMI.Location = new Point(12, 24);
        textBoxPath_SMI.Size = new Size(882, 23);
        textBoxPath_SMI.TabIndex = 0;
        textBoxPath_SMI.Name = "textBoxPath_SMI";
        textBoxPath_SMI.ReadOnly = true;

        // groupBoxInput_SMI
        groupBoxInput_SMI.Controls.Add(dataGridViewInput_SMI);
        groupBoxInput_SMI.Location = new Point(16, 183);
        groupBoxInput_SMI.Size = new Size(238, 151);
        groupBoxInput_SMI.TabIndex = 2;
        groupBoxInput_SMI.Name = "groupBoxInput_SMI";
        groupBoxInput_SMI.Text = "Все числа";
        groupBoxInput_SMI.TabStop = false;

        // groupBoxOutput_SMI
        groupBoxOutput_SMI.Controls.Add(dataGridViewResult_SMI);
        groupBoxOutput_SMI.Location = new Point(16, 344);
        groupBoxOutput_SMI.Size = new Size(238, 142);
        groupBoxOutput_SMI.TabIndex = 3;
        groupBoxOutput_SMI.Name = "groupBoxOutput_SMI";
        groupBoxOutput_SMI.Text = "Числа меньше 10";
        groupBoxOutput_SMI.TabStop = false;

        // groupBoxChart_SMI
        groupBoxChart_SMI.Controls.Add(panelChart_SMI);
        groupBoxChart_SMI.Location = new Point(266, 183);
        groupBoxChart_SMI.Size = new Size(658, 303);
        groupBoxChart_SMI.TabIndex = 4;
        groupBoxChart_SMI.Name = "groupBoxChart_SMI";
        groupBoxChart_SMI.Text = "Диаграмма результата";
        groupBoxChart_SMI.TabStop = false;

        // dataGridViewInput_SMI
        dataGridViewInput_SMI.Columns.AddRange(columnInputIndex_SMI, columnInputValue_SMI);
        dataGridViewInput_SMI.Location = new Point(12, 24);
        dataGridViewInput_SMI.Size = new Size(214, 115);
        dataGridViewInput_SMI.TabIndex = 0;
        dataGridViewInput_SMI.Name = "dataGridViewInput_SMI";
        dataGridViewInput_SMI.AllowUserToAddRows = false;
        dataGridViewInput_SMI.AllowUserToDeleteRows = false;
        dataGridViewInput_SMI.AllowUserToResizeRows = false;
        dataGridViewInput_SMI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewInput_SMI.BackgroundColor = SystemColors.Window;
        dataGridViewInput_SMI.ReadOnly = true;
        dataGridViewInput_SMI.RowHeadersVisible = false;

        // columnInputIndex_SMI
        columnInputIndex_SMI.Name = "columnInputIndex_SMI";
        columnInputIndex_SMI.HeaderText = "№";
        columnInputIndex_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // columnInputValue_SMI
        columnInputValue_SMI.Name = "columnInputValue_SMI";
        columnInputValue_SMI.HeaderText = "Число";
        columnInputValue_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // dataGridViewResult_SMI
        dataGridViewResult_SMI.Columns.AddRange(columnResultIndex_SMI, columnResultValue_SMI);
        dataGridViewResult_SMI.Location = new Point(12, 24);
        dataGridViewResult_SMI.Size = new Size(214, 106);
        dataGridViewResult_SMI.TabIndex = 0;
        dataGridViewResult_SMI.Name = "dataGridViewResult_SMI";
        dataGridViewResult_SMI.AllowUserToAddRows = false;
        dataGridViewResult_SMI.AllowUserToDeleteRows = false;
        dataGridViewResult_SMI.AllowUserToResizeRows = false;
        dataGridViewResult_SMI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewResult_SMI.BackgroundColor = SystemColors.Window;
        dataGridViewResult_SMI.ReadOnly = true;
        dataGridViewResult_SMI.RowHeadersVisible = false;

        // columnResultIndex_SMI
        columnResultIndex_SMI.Name = "columnResultIndex_SMI";
        columnResultIndex_SMI.HeaderText = "№";
        columnResultIndex_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // columnResultValue_SMI
        columnResultValue_SMI.Name = "columnResultValue_SMI";
        columnResultValue_SMI.HeaderText = "Число";
        columnResultValue_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // panelChart_SMI
        panelChart_SMI.Location = new Point(12, 24);
        panelChart_SMI.Size = new Size(634, 267);
        panelChart_SMI.TabIndex = 0;
        panelChart_SMI.Name = "panelChart_SMI";
        panelChart_SMI.BackColor = SystemColors.Window;
        panelChart_SMI.BorderStyle = BorderStyle.FixedSingle;
        panelChart_SMI.Paint += panelChart_SMI_Paint;

        // openFileDialogInput_SMI
        openFileDialogInput_SMI.FileName = "InPutFileTask5V13.txt";
        openFileDialogInput_SMI.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
        openFileDialogInput_SMI.Title = "Выбор входного файла";

        // buttonHelp_SMI
        buttonHelp_SMI.Location = new Point(831, 35);
        buttonHelp_SMI.Size = new Size(93, 37);
        buttonHelp_SMI.TabIndex = 5;
        buttonHelp_SMI.Name = "buttonHelp_SMI";
        buttonHelp_SMI.AccessibleName = "Справка";
        buttonHelp_SMI.Text = "?";
        buttonHelp_SMI.BackColor = Color.FromArgb(39, 104, 170);
        buttonHelp_SMI.ForeColor = Color.White;
        buttonHelp_SMI.UseVisualStyleBackColor = false;
        buttonHelp_SMI.Click += buttonHelp_SMI_Click;

        // buttonOpen_SMI
        buttonOpen_SMI.Location = new Point(710, 35);
        buttonOpen_SMI.Size = new Size(111, 37);
        buttonOpen_SMI.TabIndex = 6;
        buttonOpen_SMI.Name = "buttonOpen_SMI";
        buttonOpen_SMI.Text = "Открыть файл…";
        buttonOpen_SMI.BackColor = Color.FromArgb(39, 104, 170);
        buttonOpen_SMI.ForeColor = Color.White;
        buttonOpen_SMI.UseVisualStyleBackColor = false;
        buttonOpen_SMI.Click += buttonOpen_SMI_Click;

        // buttonExecute_SMI
        buttonExecute_SMI.Location = new Point(590, 35);
        buttonExecute_SMI.Name = "buttonExecute_SMI";
        buttonExecute_SMI.Size = new Size(110, 37);
        buttonExecute_SMI.TabIndex = 5;
        buttonExecute_SMI.Text = "Выполнить";
        buttonExecute_SMI.Enabled = false;
        buttonExecute_SMI.BackColor = Color.FromArgb(42, 116, 64);
        buttonExecute_SMI.ForeColor = Color.White;
        buttonExecute_SMI.UseVisualStyleBackColor = false;
        buttonExecute_SMI.Click += buttonExecute_SMI_Click;
        Controls.Add(buttonExecute_SMI);

        // FormMain_SMI
        AcceptButton = buttonExecute_SMI;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 500);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain_SMI";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Task 5 | Вариант 13 | Собянин М. И.";
        Controls.Add(groupBoxCondition_SMI);
        Controls.Add(groupBoxFile_SMI);
        Controls.Add(groupBoxInput_SMI);
        Controls.Add(groupBoxOutput_SMI);
        Controls.Add(groupBoxChart_SMI);
        Controls.Add(buttonHelp_SMI);
        Controls.Add(buttonOpen_SMI);
        ((System.ComponentModel.ISupportInitialize)dataGridViewInput_SMI).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMI).EndInit();
        groupBoxCondition_SMI.ResumeLayout(false);
        groupBoxCondition_SMI.PerformLayout();
        groupBoxFile_SMI.ResumeLayout(false);
        groupBoxFile_SMI.PerformLayout();
        groupBoxInput_SMI.ResumeLayout(false);
        groupBoxInput_SMI.PerformLayout();
        groupBoxOutput_SMI.ResumeLayout(false);
        groupBoxOutput_SMI.PerformLayout();
        groupBoxChart_SMI.ResumeLayout(false);
        groupBoxChart_SMI.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Button buttonExecute_SMI;

    private GroupBox groupBoxCondition_SMI;
    private Label labelCondition_SMI;
    private GroupBox groupBoxFile_SMI;
    private TextBox textBoxPath_SMI;
    private GroupBox groupBoxInput_SMI;
    private GroupBox groupBoxOutput_SMI;
    private GroupBox groupBoxChart_SMI;
    private DataGridView dataGridViewInput_SMI;
    private DataGridViewTextBoxColumn columnInputIndex_SMI;
    private DataGridViewTextBoxColumn columnInputValue_SMI;
    private DataGridView dataGridViewResult_SMI;
    private DataGridViewTextBoxColumn columnResultIndex_SMI;
    private DataGridViewTextBoxColumn columnResultValue_SMI;
    private Panel panelChart_SMI;
    private OpenFileDialog openFileDialogInput_SMI;
    private Button buttonHelp_SMI;
    private Button buttonOpen_SMI;
}
