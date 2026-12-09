namespace Tyuiu.SobjaninMI.Sprint6.Task3.V9;

partial class FormMain_SMI
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        groupBoxCondition_SMI = new GroupBox();
        labelCondition_SMI = new Label();
        groupBoxInput_SMI = new GroupBox();
        groupBoxOutput_SMI = new GroupBox();
        dataGridViewInput_SMI = new DataGridView();
        dataGridViewResult_SMI = new DataGridView();
        buttonHelp_SMI = new Button();
        buttonExecute_SMI = new Button();
        SuspendLayout();
        groupBoxCondition_SMI.SuspendLayout();
        groupBoxInput_SMI.SuspendLayout();
        groupBoxOutput_SMI.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewInput_SMI).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMI).BeginInit();

        // groupBoxCondition_SMI
        groupBoxCondition_SMI.Controls.Add(labelCondition_SMI);
        groupBoxCondition_SMI.Location = new Point(16, 12);
        groupBoxCondition_SMI.Size = new Size(235, 284);
        groupBoxCondition_SMI.TabIndex = 0;
        groupBoxCondition_SMI.Name = "groupBoxCondition_SMI";
        groupBoxCondition_SMI.Text = "Условие";
        groupBoxCondition_SMI.TabStop = false;

        // labelCondition_SMI
        labelCondition_SMI.Location = new Point(12, 25);
        labelCondition_SMI.Size = new Size(209, 94);
        labelCondition_SMI.TabIndex = 0;
        labelCondition_SMI.Name = "labelCondition_SMI";
        labelCondition_SMI.Text = "Дана матрица 5 × 5. Отсортировать значения в пятом столбце по возрастанию.";

        // groupBoxInput_SMI
        groupBoxInput_SMI.Controls.Add(dataGridViewInput_SMI);
        groupBoxInput_SMI.Location = new Point(263, 12);
        groupBoxInput_SMI.Size = new Size(300, 284);
        groupBoxInput_SMI.TabIndex = 1;
        groupBoxInput_SMI.Name = "groupBoxInput_SMI";
        groupBoxInput_SMI.Text = "Исходная матрица";
        groupBoxInput_SMI.TabStop = false;

        // groupBoxOutput_SMI
        groupBoxOutput_SMI.Controls.Add(dataGridViewResult_SMI);
        groupBoxOutput_SMI.Location = new Point(575, 12);
        groupBoxOutput_SMI.Size = new Size(297, 284);
        groupBoxOutput_SMI.TabIndex = 2;
        groupBoxOutput_SMI.Name = "groupBoxOutput_SMI";
        groupBoxOutput_SMI.Text = "Результат";
        groupBoxOutput_SMI.TabStop = false;

        // dataGridViewInput_SMI
        dataGridViewInput_SMI.Location = new Point(12, 24);
        dataGridViewInput_SMI.Size = new Size(276, 248);
        dataGridViewInput_SMI.TabIndex = 0;
        dataGridViewInput_SMI.Name = "dataGridViewInput_SMI";
        dataGridViewInput_SMI.AllowUserToAddRows = false;
        dataGridViewInput_SMI.AllowUserToDeleteRows = false;
        dataGridViewInput_SMI.AllowUserToResizeRows = false;
        dataGridViewInput_SMI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewInput_SMI.BackgroundColor = SystemColors.Window;
        dataGridViewInput_SMI.ReadOnly = true;
        dataGridViewInput_SMI.RowHeadersVisible = false;

        // dataGridViewResult_SMI
        dataGridViewResult_SMI.Location = new Point(12, 24);
        dataGridViewResult_SMI.Size = new Size(273, 248);
        dataGridViewResult_SMI.TabIndex = 0;
        dataGridViewResult_SMI.Name = "dataGridViewResult_SMI";
        dataGridViewResult_SMI.AllowUserToAddRows = false;
        dataGridViewResult_SMI.AllowUserToDeleteRows = false;
        dataGridViewResult_SMI.AllowUserToResizeRows = false;
        dataGridViewResult_SMI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewResult_SMI.BackgroundColor = SystemColors.Window;
        dataGridViewResult_SMI.ReadOnly = true;
        dataGridViewResult_SMI.RowHeadersVisible = false;

        // buttonHelp_SMI
        buttonHelp_SMI.Location = new Point(684, 310);
        buttonHelp_SMI.Size = new Size(44, 32);
        buttonHelp_SMI.TabIndex = 3;
        buttonHelp_SMI.Name = "buttonHelp_SMI";
        buttonHelp_SMI.AccessibleName = "Справка";
        buttonHelp_SMI.Text = "?";
        buttonHelp_SMI.UseVisualStyleBackColor = true;
        buttonHelp_SMI.Click += buttonHelp_SMI_Click;

        // buttonExecute_SMI
        buttonExecute_SMI.Location = new Point(739, 310);
        buttonExecute_SMI.Size = new Size(133, 32);
        buttonExecute_SMI.TabIndex = 4;
        buttonExecute_SMI.Name = "buttonExecute_SMI";
        buttonExecute_SMI.Text = "Сортировать";
        buttonExecute_SMI.UseVisualStyleBackColor = true;
        buttonExecute_SMI.Click += buttonExecute_SMI_Click;

        // FormMain_SMI
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(888, 362);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain_SMI";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Task 3 | Вариант 9 | Собянин М. И.";
        AcceptButton = buttonExecute_SMI;
        Controls.Add(groupBoxCondition_SMI);
        Controls.Add(groupBoxInput_SMI);
        Controls.Add(groupBoxOutput_SMI);
        Controls.Add(buttonHelp_SMI);
        Controls.Add(buttonExecute_SMI);
        ((System.ComponentModel.ISupportInitialize)dataGridViewInput_SMI).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMI).EndInit();
        groupBoxCondition_SMI.ResumeLayout(false);
        groupBoxCondition_SMI.PerformLayout();
        groupBoxInput_SMI.ResumeLayout(false);
        groupBoxInput_SMI.PerformLayout();
        groupBoxOutput_SMI.ResumeLayout(false);
        groupBoxOutput_SMI.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox groupBoxCondition_SMI;
    private Label labelCondition_SMI;
    private GroupBox groupBoxInput_SMI;
    private GroupBox groupBoxOutput_SMI;
    private DataGridView dataGridViewInput_SMI;
    private DataGridView dataGridViewResult_SMI;
    private Button buttonHelp_SMI;
    private Button buttonExecute_SMI;
}
