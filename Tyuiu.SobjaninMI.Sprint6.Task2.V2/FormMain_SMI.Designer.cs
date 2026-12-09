namespace Tyuiu.SobjaninMI.Sprint6.Task2.V2;

partial class FormMain_SMI
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        groupBoxCondition_SMI = new GroupBox();
        labelCondition_SMI = new Label();
        labelFormula_SMI = new Label();
        groupBoxOutput_SMI = new GroupBox();
        dataGridViewResult_SMI = new DataGridView();
        columnX_SMI = new DataGridViewTextBoxColumn();
        columnFunction_SMI = new DataGridViewTextBoxColumn();
        buttonHelp_SMI = new Button();
        buttonExecute_SMI = new Button();
        panelPlot_SMI = new Panel();
        groupBoxRange_SMI = new GroupBox();
        labelStart_SMI = new Label();
        labelEnd_SMI = new Label();
        textBoxStart_SMI = new TextBox();
        textBoxEnd_SMI = new TextBox();
        SuspendLayout();
        groupBoxCondition_SMI.SuspendLayout();
        groupBoxOutput_SMI.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMI).BeginInit();

        // groupBoxCondition_SMI
        groupBoxCondition_SMI.Controls.Add(labelCondition_SMI);
        groupBoxCondition_SMI.Controls.Add(labelFormula_SMI);
        groupBoxCondition_SMI.Location = new Point(16, 12);
        groupBoxCondition_SMI.Size = new Size(414, 335);
        groupBoxCondition_SMI.TabIndex = 0;
        groupBoxCondition_SMI.Name = "groupBoxCondition_SMI";
        groupBoxCondition_SMI.Text = "Условие";
        groupBoxCondition_SMI.TabStop = false;

        // labelCondition_SMI
        labelCondition_SMI.Location = new Point(12, 26);
        labelCondition_SMI.Size = new Size(386, 35);
        labelCondition_SMI.TabIndex = 0;
        labelCondition_SMI.Name = "labelCondition_SMI";
        labelCondition_SMI.Text = "Вычислить F(X) от −5 до 5 с шагом 1. При нулевом знаменателе вернуть 0.";

        // labelFormula_SMI
        labelFormula_SMI.Location = new Point(12, 64);
        labelFormula_SMI.Size = new Size(386, 22);
        labelFormula_SMI.TabIndex = 1;
        labelFormula_SMI.Name = "labelFormula_SMI";
        labelFormula_SMI.Text = "F(X) = sin(X) + 2 / (3X + 0,5) − 2 × cos(X) × 2X";

        // groupBoxOutput_SMI
        groupBoxOutput_SMI.Controls.Add(dataGridViewResult_SMI);
        groupBoxOutput_SMI.Location = new Point(442, 12);
        groupBoxOutput_SMI.Size = new Size(520, 414);
        groupBoxOutput_SMI.TabIndex = 1;
        groupBoxOutput_SMI.Name = "groupBoxOutput_SMI";
        groupBoxOutput_SMI.Text = "Вывод данных";
        groupBoxOutput_SMI.TabStop = false;

        // dataGridViewResult_SMI
        dataGridViewResult_SMI.Columns.AddRange(columnX_SMI, columnFunction_SMI);
        dataGridViewResult_SMI.Location = new Point(12, 24);
        dataGridViewResult_SMI.Size = new Size(132, 378);
        dataGridViewResult_SMI.TabIndex = 0;
        dataGridViewResult_SMI.Name = "dataGridViewResult_SMI";
        dataGridViewResult_SMI.AllowUserToAddRows = false;
        dataGridViewResult_SMI.AllowUserToDeleteRows = false;
        dataGridViewResult_SMI.AllowUserToResizeRows = false;
        dataGridViewResult_SMI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewResult_SMI.BackgroundColor = SystemColors.Window;
        dataGridViewResult_SMI.ReadOnly = true;
        dataGridViewResult_SMI.RowHeadersVisible = false;

        // columnX_SMI
        columnX_SMI.Name = "columnX_SMI";
        columnX_SMI.HeaderText = "X";
        columnX_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // columnFunction_SMI
        columnFunction_SMI.Name = "columnFunction_SMI";
        columnFunction_SMI.HeaderText = "F(X)";
        columnFunction_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // buttonHelp_SMI
        buttonHelp_SMI.Location = new Point(202, 378);
        buttonHelp_SMI.Size = new Size(100, 36);
        buttonHelp_SMI.TabIndex = 2;
        buttonHelp_SMI.Name = "buttonHelp_SMI";
        buttonHelp_SMI.AccessibleName = "Справка";
        buttonHelp_SMI.Text = "?";
        buttonHelp_SMI.BackColor = Color.FromArgb(39, 104, 170);
        buttonHelp_SMI.ForeColor = Color.White;
        buttonHelp_SMI.UseVisualStyleBackColor = false;
        buttonHelp_SMI.Click += buttonHelp_SMI_Click;

        // buttonExecute_SMI
        buttonExecute_SMI.Location = new Point(312, 378);
        buttonExecute_SMI.Size = new Size(118, 36);
        buttonExecute_SMI.TabIndex = 3;
        buttonExecute_SMI.Name = "buttonExecute_SMI";
        buttonExecute_SMI.Text = "Выполнить";
        buttonExecute_SMI.BackColor = Color.FromArgb(42, 116, 64);
        buttonExecute_SMI.ForeColor = Color.White;
        buttonExecute_SMI.UseVisualStyleBackColor = false;
        buttonExecute_SMI.Click += buttonExecute_SMI_Click;

        // panelPlot_SMI
        panelPlot_SMI.Location = new Point(154, 24);
        panelPlot_SMI.Name = "panelPlot_SMI";
        panelPlot_SMI.Size = new Size(354, 378);
        panelPlot_SMI.TabIndex = 1;
        panelPlot_SMI.BackColor = SystemColors.Window;
        panelPlot_SMI.BorderStyle = BorderStyle.FixedSingle;
        panelPlot_SMI.Paint += panelPlot_SMI_Paint;
        groupBoxOutput_SMI.Controls.Add(panelPlot_SMI);

        // groupBoxRange_SMI
        groupBoxRange_SMI.Location = new Point(16, 357);
        groupBoxRange_SMI.Name = "groupBoxRange_SMI";
        groupBoxRange_SMI.Size = new Size(174, 69);
        groupBoxRange_SMI.TabIndex = 1;
        groupBoxRange_SMI.Text = "Ввод данных";
        groupBoxRange_SMI.TabStop = false;
        Controls.Add(groupBoxRange_SMI);

        // labelStart_SMI
        labelStart_SMI.Location = new Point(12, 20);
        labelStart_SMI.Name = "labelStart_SMI";
        labelStart_SMI.Size = new Size(76, 15);
        labelStart_SMI.TabIndex = 0;
        labelStart_SMI.Text = "Начало";
        groupBoxRange_SMI.Controls.Add(labelStart_SMI);

        // labelEnd_SMI
        labelEnd_SMI.Location = new Point(96, 20);
        labelEnd_SMI.Name = "labelEnd_SMI";
        labelEnd_SMI.Size = new Size(64, 15);
        labelEnd_SMI.TabIndex = 1;
        labelEnd_SMI.Text = "Конец";
        groupBoxRange_SMI.Controls.Add(labelEnd_SMI);

        // textBoxStart_SMI
        textBoxStart_SMI.Location = new Point(12, 38);
        textBoxStart_SMI.Name = "textBoxStart_SMI";
        textBoxStart_SMI.Size = new Size(72, 23);
        textBoxStart_SMI.TabIndex = 2;
        textBoxStart_SMI.ReadOnly = true;
        textBoxStart_SMI.Text = "-5";
        groupBoxRange_SMI.Controls.Add(textBoxStart_SMI);

        // textBoxEnd_SMI
        textBoxEnd_SMI.Location = new Point(96, 38);
        textBoxEnd_SMI.Name = "textBoxEnd_SMI";
        textBoxEnd_SMI.Size = new Size(64, 23);
        textBoxEnd_SMI.TabIndex = 3;
        textBoxEnd_SMI.ReadOnly = true;
        textBoxEnd_SMI.Text = "5";
        groupBoxRange_SMI.Controls.Add(textBoxEnd_SMI);

        // FormMain_SMI
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(978, 440);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain_SMI";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Task 2 | Вариант 2 | Собянин М. И.";
        AcceptButton = buttonExecute_SMI;
        Controls.Add(groupBoxCondition_SMI);
        Controls.Add(groupBoxOutput_SMI);
        Controls.Add(buttonHelp_SMI);
        Controls.Add(buttonExecute_SMI);
        ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SMI).EndInit();
        groupBoxCondition_SMI.ResumeLayout(false);
        groupBoxCondition_SMI.PerformLayout();
        groupBoxOutput_SMI.ResumeLayout(false);
        groupBoxOutput_SMI.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TextBox textBoxEnd_SMI;

    private TextBox textBoxStart_SMI;

    private Label labelEnd_SMI;

    private Label labelStart_SMI;

    private GroupBox groupBoxRange_SMI;

    private Panel panelPlot_SMI;

    private GroupBox groupBoxCondition_SMI;
    private Label labelCondition_SMI;
    private Label labelFormula_SMI;
    private GroupBox groupBoxOutput_SMI;
    private DataGridView dataGridViewResult_SMI;
    private DataGridViewTextBoxColumn columnX_SMI;
    private DataGridViewTextBoxColumn columnFunction_SMI;
    private Button buttonHelp_SMI;
    private Button buttonExecute_SMI;
}
