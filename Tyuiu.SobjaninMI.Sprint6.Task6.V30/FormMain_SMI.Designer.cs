namespace Tyuiu.SobjaninMI.Sprint6.Task6.V30;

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
        textBoxIn_SMI = new TextBox();
        textBoxOut_SMI = new TextBox();
        openFileDialogInput_SMI = new OpenFileDialog();
        buttonHelp_SMI = new Button();
        buttonOpen_SMI = new Button();
        buttonExecute_SMI = new Button();
        SuspendLayout();
        groupBoxCondition_SMI.SuspendLayout();
        groupBoxFile_SMI.SuspendLayout();
        groupBoxInput_SMI.SuspendLayout();
        groupBoxOutput_SMI.SuspendLayout();

        // groupBoxCondition_SMI
        groupBoxCondition_SMI.Controls.Add(labelCondition_SMI);
        groupBoxCondition_SMI.Location = new Point(16, 57);
        groupBoxCondition_SMI.Size = new Size(798, 68);
        groupBoxCondition_SMI.TabIndex = 0;
        groupBoxCondition_SMI.Name = "groupBoxCondition_SMI";
        groupBoxCondition_SMI.Text = "Условие";
        groupBoxCondition_SMI.TabStop = false;

        // labelCondition_SMI
        labelCondition_SMI.Location = new Point(12, 22);
        labelCondition_SMI.Size = new Size(772, 38);
        labelCondition_SMI.TabIndex = 0;
        labelCondition_SMI.Name = "labelCondition_SMI";
        labelCondition_SMI.Text = "Загрузить текстовый файл. Взять четвёртое слово каждой строки и вывести слова через пробел.";

        // groupBoxFile_SMI
        groupBoxFile_SMI.Controls.Add(textBoxPath_SMI);
        groupBoxFile_SMI.Location = new Point(16, 132);
        groupBoxFile_SMI.Size = new Size(798, 53);
        groupBoxFile_SMI.TabIndex = 1;
        groupBoxFile_SMI.Name = "groupBoxFile_SMI";
        groupBoxFile_SMI.Text = "Входной файл";
        groupBoxFile_SMI.TabStop = false;

        // textBoxPath_SMI
        textBoxPath_SMI.Location = new Point(12, 21);
        textBoxPath_SMI.Size = new Size(772, 23);
        textBoxPath_SMI.TabIndex = 0;
        textBoxPath_SMI.Name = "textBoxPath_SMI";
        textBoxPath_SMI.ReadOnly = true;

        // groupBoxInput_SMI
        groupBoxInput_SMI.Controls.Add(textBoxIn_SMI);
        groupBoxInput_SMI.Location = new Point(16, 193);
        groupBoxInput_SMI.Size = new Size(393, 273);
        groupBoxInput_SMI.TabIndex = 2;
        groupBoxInput_SMI.Name = "groupBoxInput_SMI";
        groupBoxInput_SMI.Text = "Текст из файла";
        groupBoxInput_SMI.TabStop = false;

        // groupBoxOutput_SMI
        groupBoxOutput_SMI.Controls.Add(textBoxOut_SMI);
        groupBoxOutput_SMI.Location = new Point(421, 193);
        groupBoxOutput_SMI.Size = new Size(393, 273);
        groupBoxOutput_SMI.TabIndex = 3;
        groupBoxOutput_SMI.Name = "groupBoxOutput_SMI";
        groupBoxOutput_SMI.Text = "Четвёртые слова";
        groupBoxOutput_SMI.TabStop = false;

        // textBoxIn_SMI
        textBoxIn_SMI.Location = new Point(12, 24);
        textBoxIn_SMI.Size = new Size(369, 237);
        textBoxIn_SMI.TabIndex = 0;
        textBoxIn_SMI.Name = "textBoxIn_SMI";
        textBoxIn_SMI.ReadOnly = true;
        textBoxIn_SMI.Multiline = true;
        textBoxIn_SMI.ScrollBars = ScrollBars.Vertical;

        // textBoxOut_SMI
        textBoxOut_SMI.Location = new Point(12, 24);
        textBoxOut_SMI.Size = new Size(369, 237);
        textBoxOut_SMI.TabIndex = 0;
        textBoxOut_SMI.Name = "textBoxOut_SMI";
        textBoxOut_SMI.ReadOnly = true;
        textBoxOut_SMI.Multiline = true;
        textBoxOut_SMI.ScrollBars = ScrollBars.Vertical;

        // openFileDialogInput_SMI
        openFileDialogInput_SMI.FileName = "InPutFileTask6V30.txt";
        openFileDialogInput_SMI.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
        openFileDialogInput_SMI.Title = "Выбор входного файла";

        // buttonHelp_SMI
        buttonHelp_SMI.Location = new Point(736, 12);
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
        buttonOpen_SMI.Text = "Открыть файл…";
        buttonOpen_SMI.UseVisualStyleBackColor = true;
        buttonOpen_SMI.Click += buttonOpen_SMI_Click;

        // buttonExecute_SMI
        buttonExecute_SMI.Location = new Point(168, 12);
        buttonExecute_SMI.Size = new Size(140, 36);
        buttonExecute_SMI.TabIndex = 6;
        buttonExecute_SMI.Name = "buttonExecute_SMI";
        buttonExecute_SMI.Text = "Найти слова";
        buttonExecute_SMI.UseVisualStyleBackColor = true;
        buttonExecute_SMI.Enabled = false;
        buttonExecute_SMI.Click += buttonExecute_SMI_Click;

        // FormMain_SMI
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(830, 480);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain_SMI";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Task 6 | Вариант 30 | Собянин М. И.";
        AcceptButton = buttonExecute_SMI;
        Controls.Add(groupBoxCondition_SMI);
        Controls.Add(groupBoxFile_SMI);
        Controls.Add(groupBoxInput_SMI);
        Controls.Add(groupBoxOutput_SMI);
        Controls.Add(buttonHelp_SMI);
        Controls.Add(buttonOpen_SMI);
        Controls.Add(buttonExecute_SMI);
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
    private TextBox textBoxIn_SMI;
    private TextBox textBoxOut_SMI;
    private OpenFileDialog openFileDialogInput_SMI;
    private Button buttonHelp_SMI;
    private Button buttonOpen_SMI;
    private Button buttonExecute_SMI;
}
