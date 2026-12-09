namespace Tyuiu.SobjaninMI.Sprint6.Task1.V9;

partial class FormMain_SMI
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        groupBoxCondition_SMI = new GroupBox();
        labelCondition_SMI = new Label();
        labelFormula_SMI = new Label();
        groupBoxOutput_SMI = new GroupBox();
        textBoxResult_SMI = new TextBox();
        buttonHelp_SMI = new Button();
        buttonExecute_SMI = new Button();
        groupBoxRange_SMI = new GroupBox();
        labelStart_SMI = new Label();
        labelEnd_SMI = new Label();
        textBoxStart_SMI = new TextBox();
        textBoxEnd_SMI = new TextBox();
        groupBoxCondition_SMI.SuspendLayout();
        groupBoxOutput_SMI.SuspendLayout();
        groupBoxRange_SMI.SuspendLayout();
        SuspendLayout();
        // 
        // groupBoxCondition_SMI
        // 
        groupBoxCondition_SMI.Controls.Add(labelCondition_SMI);
        groupBoxCondition_SMI.Controls.Add(labelFormula_SMI);
        groupBoxCondition_SMI.Location = new Point(16, 12);
        groupBoxCondition_SMI.Name = "groupBoxCondition_SMI";
        groupBoxCondition_SMI.Size = new Size(410, 295);
        groupBoxCondition_SMI.TabIndex = 0;
        groupBoxCondition_SMI.TabStop = false;
        groupBoxCondition_SMI.Text = "Условие";
        // 
        // labelCondition_SMI
        // 
        labelCondition_SMI.Location = new Point(12, 26);
        labelCondition_SMI.Name = "labelCondition_SMI";
        labelCondition_SMI.Size = new Size(382, 35);
        labelCondition_SMI.TabIndex = 0;
        labelCondition_SMI.Text = "Вычислить F(X) для целых X от −5 до 5. При нулевом знаменателе вернуть 0.";
        // 
        // labelFormula_SMI
        // 
        labelFormula_SMI.Location = new Point(12, 64);
        labelFormula_SMI.Name = "labelFormula_SMI";
        labelFormula_SMI.Size = new Size(382, 22);
        labelFormula_SMI.TabIndex = 1;
        labelFormula_SMI.Text = "F(X) = 2X − 4 + (2X − 1) / (sin(X) + 1)";
        // 
        // groupBoxOutput_SMI
        // 
        groupBoxOutput_SMI.Controls.Add(textBoxResult_SMI);
        groupBoxOutput_SMI.Location = new Point(438, 12);
        groupBoxOutput_SMI.Name = "groupBoxOutput_SMI";
        groupBoxOutput_SMI.Size = new Size(300, 374);
        groupBoxOutput_SMI.TabIndex = 1;
        groupBoxOutput_SMI.TabStop = false;
        groupBoxOutput_SMI.Text = "Вывод данных";
        // 
        // textBoxResult_SMI
        // 
        textBoxResult_SMI.Font = new Font("Consolas", 10F);
        textBoxResult_SMI.Location = new Point(12, 24);
        textBoxResult_SMI.Multiline = true;
        textBoxResult_SMI.Name = "textBoxResult_SMI";
        textBoxResult_SMI.ReadOnly = true;
        textBoxResult_SMI.ScrollBars = ScrollBars.Both;
        textBoxResult_SMI.Size = new Size(276, 338);
        textBoxResult_SMI.TabIndex = 0;
        textBoxResult_SMI.WordWrap = false;
        // 
        // buttonHelp_SMI
        // 
        buttonHelp_SMI.BackColor = Color.FromArgb(39, 104, 170);
        buttonHelp_SMI.ForeColor = Color.White;
        buttonHelp_SMI.Location = new Point(202, 338);
        buttonHelp_SMI.Name = "buttonHelp_SMI";
        buttonHelp_SMI.Size = new Size(100, 36);
        buttonHelp_SMI.TabIndex = 2;
        buttonHelp_SMI.AccessibleName = "Справка";
        buttonHelp_SMI.Text = "?";
        buttonHelp_SMI.UseVisualStyleBackColor = false;
        buttonHelp_SMI.Click += buttonHelp_SMI_Click;
        // 
        // buttonExecute_SMI
        // 
        buttonExecute_SMI.BackColor = Color.FromArgb(42, 116, 64);
        buttonExecute_SMI.ForeColor = Color.White;
        buttonExecute_SMI.Location = new Point(308, 338);
        buttonExecute_SMI.Name = "buttonExecute_SMI";
        buttonExecute_SMI.Size = new Size(114, 36);
        buttonExecute_SMI.TabIndex = 3;
        buttonExecute_SMI.Text = "Выполнить";
        buttonExecute_SMI.UseVisualStyleBackColor = false;
        buttonExecute_SMI.Click += buttonExecute_SMI_Click;
        // 
        // groupBoxRange_SMI
        // 
        groupBoxRange_SMI.Controls.Add(labelStart_SMI);
        groupBoxRange_SMI.Controls.Add(labelEnd_SMI);
        groupBoxRange_SMI.Controls.Add(textBoxStart_SMI);
        groupBoxRange_SMI.Controls.Add(textBoxEnd_SMI);
        groupBoxRange_SMI.Location = new Point(16, 317);
        groupBoxRange_SMI.Name = "groupBoxRange_SMI";
        groupBoxRange_SMI.Size = new Size(174, 69);
        groupBoxRange_SMI.TabIndex = 1;
        groupBoxRange_SMI.TabStop = false;
        groupBoxRange_SMI.Text = "Ввод данных";
        // 
        // labelStart_SMI
        // 
        labelStart_SMI.Location = new Point(12, 20);
        labelStart_SMI.Name = "labelStart_SMI";
        labelStart_SMI.Size = new Size(76, 15);
        labelStart_SMI.TabIndex = 0;
        labelStart_SMI.Text = "Начало";
        // 
        // labelEnd_SMI
        // 
        labelEnd_SMI.Location = new Point(96, 20);
        labelEnd_SMI.Name = "labelEnd_SMI";
        labelEnd_SMI.Size = new Size(64, 15);
        labelEnd_SMI.TabIndex = 1;
        labelEnd_SMI.Text = "Конец";
        // 
        // textBoxStart_SMI
        // 
        textBoxStart_SMI.Location = new Point(12, 38);
        textBoxStart_SMI.Name = "textBoxStart_SMI";
        textBoxStart_SMI.ReadOnly = true;
        textBoxStart_SMI.Size = new Size(72, 23);
        textBoxStart_SMI.TabIndex = 2;
        textBoxStart_SMI.Text = "-5";
        // 
        // textBoxEnd_SMI
        // 
        textBoxEnd_SMI.Location = new Point(96, 38);
        textBoxEnd_SMI.Name = "textBoxEnd_SMI";
        textBoxEnd_SMI.ReadOnly = true;
        textBoxEnd_SMI.Size = new Size(64, 23);
        textBoxEnd_SMI.TabIndex = 3;
        textBoxEnd_SMI.Text = "5";
        // 
        // FormMain_SMI
        // 
        AcceptButton = buttonExecute_SMI;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(754, 400);
        Controls.Add(groupBoxRange_SMI);
        Controls.Add(groupBoxCondition_SMI);
        Controls.Add(groupBoxOutput_SMI);
        Controls.Add(buttonHelp_SMI);
        Controls.Add(buttonExecute_SMI);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain_SMI";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Task 1 | Вариант 9 | Собянин М. И.";
        groupBoxCondition_SMI.ResumeLayout(false);
        groupBoxOutput_SMI.ResumeLayout(false);
        groupBoxOutput_SMI.PerformLayout();
        groupBoxRange_SMI.ResumeLayout(false);
        groupBoxRange_SMI.PerformLayout();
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
    private TextBox textBoxResult_SMI;
    private Button buttonHelp_SMI;
    private Button buttonExecute_SMI;
}
