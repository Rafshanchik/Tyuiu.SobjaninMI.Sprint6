namespace Tyuiu.SobjaninMI.Sprint6.Task4.V17;

partial class FormMain_SMI
{
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            saveFileDialogOutput_SMI?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        groupBoxCondition_SMI = new GroupBox();
        labelCondition_SMI = new Label();
        labelFormula_SMI = new Label();
        groupBoxOutput_SMI = new GroupBox();
        groupBoxPlot_SMI = new GroupBox();
        textBoxResult_SMI = new TextBox();
        panelPlot_SMI = new Panel();
        saveFileDialogOutput_SMI = new SaveFileDialog();
        buttonHelp_SMI = new Button();
        buttonExecute_SMI = new Button();
        buttonSave_SMI = new Button();
        groupBoxRange_SMI = new GroupBox();
        labelStart_SMI = new Label();
        labelEnd_SMI = new Label();
        textBoxStart_SMI = new TextBox();
        textBoxEnd_SMI = new TextBox();
        SuspendLayout();
        groupBoxCondition_SMI.SuspendLayout();
        groupBoxOutput_SMI.SuspendLayout();
        groupBoxPlot_SMI.SuspendLayout();

        // groupBoxCondition_SMI
        groupBoxCondition_SMI.Controls.Add(labelCondition_SMI);
        groupBoxCondition_SMI.Controls.Add(labelFormula_SMI);
        groupBoxCondition_SMI.Location = new Point(16, 12);
        groupBoxCondition_SMI.Size = new Size(445, 93);
        groupBoxCondition_SMI.TabIndex = 0;
        groupBoxCondition_SMI.Name = "groupBoxCondition_SMI";
        groupBoxCondition_SMI.Text = "Условие";
        groupBoxCondition_SMI.TabStop = false;

        // labelCondition_SMI
        labelCondition_SMI.Location = new Point(12, 25);
        labelCondition_SMI.Size = new Size(418, 36);
        labelCondition_SMI.TabIndex = 0;
        labelCondition_SMI.Name = "labelCondition_SMI";
        labelCondition_SMI.Text = "Вычислить F(X) от −5 до 5 с шагом 1. При нулевом знаменателе вернуть 0.";

        // labelFormula_SMI
        labelFormula_SMI.Location = new Point(12, 63);
        labelFormula_SMI.Size = new Size(418, 22);
        labelFormula_SMI.TabIndex = 1;
        labelFormula_SMI.Name = "labelFormula_SMI";
        labelFormula_SMI.Text = "F(X) = sin(X) / (X + 1,7) − cos(X) × 4X − 6";

        // groupBoxOutput_SMI
        groupBoxOutput_SMI.Controls.Add(textBoxResult_SMI);
        groupBoxOutput_SMI.Location = new Point(16, 115);
        groupBoxOutput_SMI.Size = new Size(235, 383);
        groupBoxOutput_SMI.TabIndex = 1;
        groupBoxOutput_SMI.Name = "groupBoxOutput_SMI";
        groupBoxOutput_SMI.Text = "Таблица значений";
        groupBoxOutput_SMI.TabStop = false;

        // groupBoxPlot_SMI
        groupBoxPlot_SMI.Controls.Add(panelPlot_SMI);
        groupBoxPlot_SMI.Location = new Point(263, 115);
        groupBoxPlot_SMI.Size = new Size(703, 383);
        groupBoxPlot_SMI.TabIndex = 2;
        groupBoxPlot_SMI.Name = "groupBoxPlot_SMI";
        groupBoxPlot_SMI.Text = "График функции";
        groupBoxPlot_SMI.TabStop = false;

        // textBoxResult_SMI
        textBoxResult_SMI.Location = new Point(12, 24);
        textBoxResult_SMI.Size = new Size(211, 347);
        textBoxResult_SMI.TabIndex = 0;
        textBoxResult_SMI.Name = "textBoxResult_SMI";
        textBoxResult_SMI.ReadOnly = true;
        textBoxResult_SMI.Multiline = true;
        textBoxResult_SMI.ScrollBars = ScrollBars.Both;
        textBoxResult_SMI.WordWrap = false;
        textBoxResult_SMI.Font = new Font("Consolas", 10F);

        // panelPlot_SMI
        panelPlot_SMI.Location = new Point(12, 24);
        panelPlot_SMI.Size = new Size(679, 347);
        panelPlot_SMI.TabIndex = 0;
        panelPlot_SMI.Name = "panelPlot_SMI";
        panelPlot_SMI.BackColor = SystemColors.Window;
        panelPlot_SMI.BorderStyle = BorderStyle.FixedSingle;
        panelPlot_SMI.Paint += panelPlot_SMI_Paint;

        // saveFileDialogOutput_SMI
        saveFileDialogOutput_SMI.DefaultExt = "txt";
        saveFileDialogOutput_SMI.FileName = "OutPutFileTask4V17.txt";
        saveFileDialogOutput_SMI.Filter = "Текстовые файлы (*.txt)|*.txt";
        saveFileDialogOutput_SMI.Title = "Сохранение результата";

        // buttonHelp_SMI
        buttonHelp_SMI.Location = new Point(878, 36);
        buttonHelp_SMI.Size = new Size(88, 37);
        buttonHelp_SMI.TabIndex = 3;
        buttonHelp_SMI.Name = "buttonHelp_SMI";
        buttonHelp_SMI.AccessibleName = "Справка";
        buttonHelp_SMI.Text = "?";
        buttonHelp_SMI.BackColor = Color.FromArgb(39, 104, 170);
        buttonHelp_SMI.ForeColor = Color.White;
        buttonHelp_SMI.UseVisualStyleBackColor = false;
        buttonHelp_SMI.Click += buttonHelp_SMI_Click;

        // buttonExecute_SMI
        buttonExecute_SMI.Location = new Point(660, 36);
        buttonExecute_SMI.Size = new Size(99, 37);
        buttonExecute_SMI.TabIndex = 4;
        buttonExecute_SMI.Name = "buttonExecute_SMI";
        buttonExecute_SMI.Text = "Выполнить";
        buttonExecute_SMI.BackColor = Color.FromArgb(42, 116, 64);
        buttonExecute_SMI.ForeColor = Color.White;
        buttonExecute_SMI.UseVisualStyleBackColor = false;
        buttonExecute_SMI.Click += buttonExecute_SMI_Click;

        // buttonSave_SMI
        buttonSave_SMI.Location = new Point(769, 36);
        buttonSave_SMI.Size = new Size(99, 37);
        buttonSave_SMI.TabIndex = 5;
        buttonSave_SMI.Name = "buttonSave_SMI";
        buttonSave_SMI.Text = "Сохранить…";
        buttonSave_SMI.BackColor = Color.FromArgb(39, 104, 170);
        buttonSave_SMI.ForeColor = Color.White;
        buttonSave_SMI.UseVisualStyleBackColor = false;
        buttonSave_SMI.Enabled = false;
        buttonSave_SMI.Click += buttonSave_SMI_Click;

        // groupBoxRange_SMI
        groupBoxRange_SMI.Location = new Point(473, 18);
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
        ClientSize = new Size(982, 512);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain_SMI";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Task 4 | Вариант 17 | Собянин М. И.";
        AcceptButton = buttonExecute_SMI;
        Controls.Add(groupBoxCondition_SMI);
        Controls.Add(groupBoxOutput_SMI);
        Controls.Add(groupBoxPlot_SMI);
        Controls.Add(buttonHelp_SMI);
        Controls.Add(buttonExecute_SMI);
        Controls.Add(buttonSave_SMI);
        groupBoxCondition_SMI.ResumeLayout(false);
        groupBoxCondition_SMI.PerformLayout();
        groupBoxOutput_SMI.ResumeLayout(false);
        groupBoxOutput_SMI.PerformLayout();
        groupBoxPlot_SMI.ResumeLayout(false);
        groupBoxPlot_SMI.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TextBox textBoxEnd_SMI;

    private TextBox textBoxStart_SMI;

    private Label labelEnd_SMI;

    private Label labelStart_SMI;

    private GroupBox groupBoxRange_SMI;

    private GroupBox groupBoxCondition_SMI;
    private Label labelCondition_SMI;
    private Label labelFormula_SMI;
    private GroupBox groupBoxOutput_SMI;
    private GroupBox groupBoxPlot_SMI;
    private TextBox textBoxResult_SMI;
    private Panel panelPlot_SMI;
    private SaveFileDialog saveFileDialogOutput_SMI;
    private Button buttonHelp_SMI;
    private Button buttonExecute_SMI;
    private Button buttonSave_SMI;
}
