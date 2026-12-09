namespace Tyuiu.SobjaninMI.Sprint6.Task0.V30
{
    partial class FormMain_SMI
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBoxCondition_SMI = new GroupBox();
            labelCondition_SMI = new Label();
            pictureBoxFormula_SMI = new PictureBox();
            groupBoxInput_SMI = new GroupBox();
            labelInputX_SMI = new Label();
            textBoxInputX_SMI = new TextBox();
            groupBoxOutput_SMI = new GroupBox();
            labelResult_SMI = new Label();
            textBoxResult_SMI = new TextBox();
            buttonHelp_SMI = new Button();
            buttonExecute_SMI = new Button();
            groupBoxCondition_SMI.SuspendLayout();
            groupBoxInput_SMI.SuspendLayout();
            groupBoxOutput_SMI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_SMI).BeginInit();
            SuspendLayout();
            //
            // groupBoxCondition_SMI
            //
            groupBoxCondition_SMI.Controls.Add(labelCondition_SMI);
            groupBoxCondition_SMI.Controls.Add(pictureBoxFormula_SMI);
            groupBoxCondition_SMI.Location = new Point(18, 18);
            groupBoxCondition_SMI.Name = "groupBoxCondition_SMI";
            groupBoxCondition_SMI.Size = new Size(712, 145);
            groupBoxCondition_SMI.TabIndex = 0;
            groupBoxCondition_SMI.TabStop = false;
            groupBoxCondition_SMI.Text = "Условие";
            //
            // labelCondition_SMI
            //
            labelCondition_SMI.Location = new Point(16, 32);
            labelCondition_SMI.Name = "labelCondition_SMI";
            labelCondition_SMI.Size = new Size(430, 50);
            labelCondition_SMI.TabIndex = 0;
            labelCondition_SMI.Text = "Вычислить значение выражения при x = 3.\r\nОкруглить результат до трёх знаков после запятой.";
            //
            // pictureBoxFormula_SMI
            //
            pictureBoxFormula_SMI.AccessibleName = "y от x равно x, умноженному на квадратный корень из суммы x и 3";
            pictureBoxFormula_SMI.Image = Properties.Resources.Task0_V30_formula;
            pictureBoxFormula_SMI.Location = new Point(470, 29);
            pictureBoxFormula_SMI.Name = "pictureBoxFormula_SMI";
            pictureBoxFormula_SMI.Size = new Size(224, 55);
            pictureBoxFormula_SMI.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFormula_SMI.TabIndex = 1;
            pictureBoxFormula_SMI.TabStop = false;
            //
            // groupBoxInput_SMI
            //
            groupBoxInput_SMI.Controls.Add(labelInputX_SMI);
            groupBoxInput_SMI.Controls.Add(textBoxInputX_SMI);
            groupBoxInput_SMI.Location = new Point(18, 175);
            groupBoxInput_SMI.Name = "groupBoxInput_SMI";
            groupBoxInput_SMI.Size = new Size(350, 104);
            groupBoxInput_SMI.TabIndex = 1;
            groupBoxInput_SMI.TabStop = false;
            groupBoxInput_SMI.Text = "Ввод данных";
            //
            // labelInputX_SMI
            //
            labelInputX_SMI.AutoSize = true;
            labelInputX_SMI.Location = new Point(16, 30);
            labelInputX_SMI.Name = "labelInputX_SMI";
            labelInputX_SMI.Size = new Size(86, 15);
            labelInputX_SMI.TabIndex = 0;
            labelInputX_SMI.Text = "Переменная X";
            //
            // textBoxInputX_SMI
            //
            textBoxInputX_SMI.Location = new Point(16, 51);
            textBoxInputX_SMI.Name = "textBoxInputX_SMI";
            textBoxInputX_SMI.Size = new Size(318, 23);
            textBoxInputX_SMI.TabIndex = 1;
            textBoxInputX_SMI.Text = "3";
            //
            // groupBoxOutput_SMI
            //
            groupBoxOutput_SMI.Controls.Add(labelResult_SMI);
            groupBoxOutput_SMI.Controls.Add(textBoxResult_SMI);
            groupBoxOutput_SMI.Location = new Point(380, 175);
            groupBoxOutput_SMI.Name = "groupBoxOutput_SMI";
            groupBoxOutput_SMI.Size = new Size(350, 104);
            groupBoxOutput_SMI.TabIndex = 2;
            groupBoxOutput_SMI.TabStop = false;
            groupBoxOutput_SMI.Text = "Вывод данных";

            //
            // labelResult_SMI
            //
            labelResult_SMI.AutoSize = true;
            labelResult_SMI.Location = new Point(16, 30);
            labelResult_SMI.Name = "labelResult_SMI";
            labelResult_SMI.Size = new Size(60, 15);
            labelResult_SMI.TabIndex = 0;
            labelResult_SMI.Text = "Результат";
            //
            // textBoxResult_SMI
            //
            textBoxResult_SMI.Location = new Point(16, 51);
            textBoxResult_SMI.Name = "textBoxResult_SMI";
            textBoxResult_SMI.ReadOnly = true;
            textBoxResult_SMI.Size = new Size(318, 23);
            textBoxResult_SMI.TabIndex = 1;
            //
            // buttonHelp_SMI
            //
            buttonHelp_SMI.AccessibleName = "Справка";
            buttonHelp_SMI.Location = new Point(516, 294);
            buttonHelp_SMI.Name = "buttonHelp_SMI";
            buttonHelp_SMI.Size = new Size(40, 34);
            buttonHelp_SMI.TabIndex = 4;
            buttonHelp_SMI.Text = "?";
            buttonHelp_SMI.UseVisualStyleBackColor = true;
            buttonHelp_SMI.Click += buttonHelp_SMI_Click;
            //
            // buttonExecute_SMI
            //
            buttonExecute_SMI.Location = new Point(566, 294);
            buttonExecute_SMI.Name = "buttonExecute_SMI";
            buttonExecute_SMI.Size = new Size(164, 34);
            buttonExecute_SMI.TabIndex = 3;
            buttonExecute_SMI.Text = "Выполнить";
            buttonExecute_SMI.UseVisualStyleBackColor = true;
            buttonExecute_SMI.Click += buttonExecute_SMI_Click;
            //
            // FormMain_SMI
            //
            AcceptButton = buttonExecute_SMI;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(748, 352);
            Controls.Add(buttonExecute_SMI);
            Controls.Add(buttonHelp_SMI);
            Controls.Add(groupBoxOutput_SMI);
            Controls.Add(groupBoxInput_SMI);
            Controls.Add(groupBoxCondition_SMI);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain_SMI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Task 0 | Вариант 30 | Собянин М. И.";

            groupBoxCondition_SMI.ResumeLayout(false);
            groupBoxInput_SMI.ResumeLayout(false);
            groupBoxInput_SMI.PerformLayout();
            groupBoxOutput_SMI.ResumeLayout(false);
            groupBoxOutput_SMI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_SMI).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_SMI;
        private Label labelCondition_SMI;
        private PictureBox pictureBoxFormula_SMI;
        private GroupBox groupBoxInput_SMI;
        private Label labelInputX_SMI;
        private TextBox textBoxInputX_SMI;
        private GroupBox groupBoxOutput_SMI;
        private Label labelResult_SMI;
        private TextBox textBoxResult_SMI;
        private Button buttonHelp_SMI;
        private Button buttonExecute_SMI;
    }
}
