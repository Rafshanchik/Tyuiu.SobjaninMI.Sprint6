namespace Tyuiu.SobjaninMI.Sprint6.Task7.V29;

partial class FormMain_SMI
{
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            openFileDialogInput_SMI?.Dispose();
            saveFileDialogOutput_SMI?.Dispose();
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
        dataGridViewIn_SMI = new DataGridView();
        dataGridViewOut_SMI = new DataGridView();
        openFileDialogInput_SMI = new OpenFileDialog();
        saveFileDialogOutput_SMI = new SaveFileDialog();
        buttonHelp_SMI = new Button();
        buttonOpen_SMI = new Button();
        buttonExecute_SMI = new Button();
        buttonSave_SMI = new Button();
        SuspendLayout();
        groupBoxCondition_SMI.SuspendLayout();
        groupBoxFile_SMI.SuspendLayout();
        groupBoxInput_SMI.SuspendLayout();
        groupBoxOutput_SMI.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewIn_SMI).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewOut_SMI).BeginInit();

        // groupBoxCondition_SMI
        groupBoxCondition_SMI.Controls.Add(labelCondition_SMI);
        groupBoxCondition_SMI.Location = new Point(16, 57);
        groupBoxCondition_SMI.Size = new Size(884, 68);
        groupBoxCondition_SMI.TabIndex = 0;
        groupBoxCondition_SMI.Name = "groupBoxCondition_SMI";
        groupBoxCondition_SMI.Text = "Условие";
        groupBoxCondition_SMI.TabStop = false;

        // labelCondition_SMI
        labelCondition_SMI.Location = new Point(12, 22);
        labelCondition_SMI.Size = new Size(858, 38);
        labelCondition_SMI.TabIndex = 0;
        labelCondition_SMI.Name = "labelCondition_SMI";
        labelCondition_SMI.Text = "Загрузить матрицу из CSV. В пятой строке заменить числа от −5 до 10 включительно на 99 и сохранить результат.";

        // groupBoxFile_SMI
        groupBoxFile_SMI.Controls.Add(textBoxPath_SMI);
        groupBoxFile_SMI.Location = new Point(16, 132);
        groupBoxFile_SMI.Size = new Size(884, 53);
        groupBoxFile_SMI.TabIndex = 1;
        groupBoxFile_SMI.Name = "groupBoxFile_SMI";
        groupBoxFile_SMI.Text = "Входной файл";
        groupBoxFile_SMI.TabStop = false;

        // textBoxPath_SMI
        textBoxPath_SMI.Location = new Point(12, 21);
        textBoxPath_SMI.Size = new Size(858, 23);
        textBoxPath_SMI.TabIndex = 0;
        textBoxPath_SMI.Name = "textBoxPath_SMI";
        textBoxPath_SMI.ReadOnly = true;

        // groupBoxInput_SMI
        groupBoxInput_SMI.Controls.Add(dataGridViewIn_SMI);
        groupBoxInput_SMI.Location = new Point(16, 193);
        groupBoxInput_SMI.Size = new Size(436, 293);
        groupBoxInput_SMI.TabIndex = 2;
        groupBoxInput_SMI.Name = "groupBoxInput_SMI";
        groupBoxInput_SMI.Text = "Исходная матрица";
        groupBoxInput_SMI.TabStop = false;

        // groupBoxOutput_SMI
        groupBoxOutput_SMI.Controls.Add(dataGridViewOut_SMI);
        groupBoxOutput_SMI.Location = new Point(464, 193);
        groupBoxOutput_SMI.Size = new Size(436, 293);
        groupBoxOutput_SMI.TabIndex = 3;
        groupBoxOutput_SMI.Name = "groupBoxOutput_SMI";
        groupBoxOutput_SMI.Text = "Результат";
        groupBoxOutput_SMI.TabStop = false;

        // dataGridViewIn_SMI
        dataGridViewIn_SMI.Location = new Point(12, 24);
        dataGridViewIn_SMI.Size = new Size(412, 257);
        dataGridViewIn_SMI.TabIndex = 0;
        dataGridViewIn_SMI.Name = "dataGridViewIn_SMI";
        dataGridViewIn_SMI.AllowUserToAddRows = false;
        dataGridViewIn_SMI.AllowUserToDeleteRows = false;
        dataGridViewIn_SMI.AllowUserToResizeRows = false;
        dataGridViewIn_SMI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewIn_SMI.BackgroundColor = SystemColors.Window;
        dataGridViewIn_SMI.ReadOnly = true;
        dataGridViewIn_SMI.RowHeadersVisible = false;

        // dataGridViewOut_SMI
        dataGridViewOut_SMI.Location = new Point(12, 24);
        dataGridViewOut_SMI.Size = new Size(412, 257);
        dataGridViewOut_SMI.TabIndex = 0;
        dataGridViewOut_SMI.Name = "dataGridViewOut_SMI";
        dataGridViewOut_SMI.AllowUserToAddRows = false;
        dataGridViewOut_SMI.AllowUserToDeleteRows = false;
        dataGridViewOut_SMI.AllowUserToResizeRows = false;
        dataGridViewOut_SMI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewOut_SMI.BackgroundColor = SystemColors.Window;
        dataGridViewOut_SMI.ReadOnly = true;
        dataGridViewOut_SMI.RowHeadersVisible = false;

        // openFileDialogInput_SMI
        openFileDialogInput_SMI.FileName = "InPutFileTask7V29.csv";
        openFileDialogInput_SMI.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
        openFileDialogInput_SMI.Title = "Выбор матрицы";

        // saveFileDialogOutput_SMI
        saveFileDialogOutput_SMI.DefaultExt = "csv";
        saveFileDialogOutput_SMI.FileName = "OutPutFileTask7.csv";
        saveFileDialogOutput_SMI.Filter = "Файлы CSV (*.csv)|*.csv";
        saveFileDialogOutput_SMI.Title = "Сохранение результата";

        // buttonHelp_SMI
        buttonHelp_SMI.Location = new Point(822, 12);
        buttonHelp_SMI.Size = new Size(78, 36);
        buttonHelp_SMI.TabIndex = 4;
        buttonHelp_SMI.Name = "buttonHelp_SMI";
        buttonHelp_SMI.AccessibleName = "Справка";
        buttonHelp_SMI.Text = "?";
        buttonHelp_SMI.UseVisualStyleBackColor = true;
        buttonHelp_SMI.Click += buttonHelp_SMI_Click;

        // buttonOpen_SMI
        buttonOpen_SMI.Location = new Point(16, 12);
        buttonOpen_SMI.Size = new Size(142, 36);
        buttonOpen_SMI.TabIndex = 5;
        buttonOpen_SMI.Name = "buttonOpen_SMI";
        buttonOpen_SMI.Text = "Открыть CSV…";
        buttonOpen_SMI.UseVisualStyleBackColor = true;
        buttonOpen_SMI.Click += buttonOpen_SMI_Click;

        // buttonExecute_SMI
        buttonExecute_SMI.Location = new Point(168, 12);
        buttonExecute_SMI.Size = new Size(140, 36);
        buttonExecute_SMI.TabIndex = 6;
        buttonExecute_SMI.Name = "buttonExecute_SMI";
        buttonExecute_SMI.Text = "Заменить числа";
        buttonExecute_SMI.UseVisualStyleBackColor = true;
        buttonExecute_SMI.Enabled = false;
        buttonExecute_SMI.Click += buttonExecute_SMI_Click;

        // buttonSave_SMI
        buttonSave_SMI.Location = new Point(318, 12);
        buttonSave_SMI.Size = new Size(140, 36);
        buttonSave_SMI.TabIndex = 7;
        buttonSave_SMI.Name = "buttonSave_SMI";
        buttonSave_SMI.Text = "Сохранить CSV…";
        buttonSave_SMI.UseVisualStyleBackColor = true;
        buttonSave_SMI.Enabled = false;
        buttonSave_SMI.Click += buttonSave_SMI_Click;

        // FormMain_SMI
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(916, 500);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain_SMI";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Task 7 | Вариант 29 | Собянин М. И.";
        AcceptButton = buttonExecute_SMI;
        Controls.Add(groupBoxCondition_SMI);
        Controls.Add(groupBoxFile_SMI);
        Controls.Add(groupBoxInput_SMI);
        Controls.Add(groupBoxOutput_SMI);
        Controls.Add(buttonHelp_SMI);
        Controls.Add(buttonOpen_SMI);
        Controls.Add(buttonExecute_SMI);
        Controls.Add(buttonSave_SMI);
        ((System.ComponentModel.ISupportInitialize)dataGridViewIn_SMI).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewOut_SMI).EndInit();
        groupBoxCondition_SMI.ResumeLayout(false);
        groupBoxCondition_SMI.PerformLayout();
        groupBoxFile_SMI.ResumeLayout(false);
        groupBoxFile_SMI.PerformLayout();
        groupBoxInput_SMI.ResumeLayout(false);
        groupBoxInput_SMI.PerformLayout();
        groupBoxOutput_SMI.ResumeLayout(false);
        groupBoxOutput_SMI.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox groupBoxCondition_SMI;
    private Label labelCondition_SMI;
    private GroupBox groupBoxFile_SMI;
    private TextBox textBoxPath_SMI;
    private GroupBox groupBoxInput_SMI;
    private GroupBox groupBoxOutput_SMI;
    private DataGridView dataGridViewIn_SMI;
    private DataGridView dataGridViewOut_SMI;
    private OpenFileDialog openFileDialogInput_SMI;
    private SaveFileDialog saveFileDialogOutput_SMI;
    private Button buttonHelp_SMI;
    private Button buttonOpen_SMI;
    private Button buttonExecute_SMI;
    private Button buttonSave_SMI;
}
