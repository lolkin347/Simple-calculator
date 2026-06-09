namespace Calculator
{
    partial class Calculator
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox = new TextBox();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnAdd = new Button();
            btnMultiplication = new Button();
            btnClear = new Button();
            btnSubstraction = new Button();
            btnDivision = new Button();
            btnResult = new Button();
            btn0 = new Button();
            btnComma = new Button();
            SuspendLayout();
            // 
            // textBox
            // 
            textBox.Font = new Font("Segoe UI", 15F);
            textBox.Location = new Point(12, 12);
            textBox.Name = "textBox";
            textBox.Size = new Size(551, 41);
            textBox.TabIndex = 0;
            textBox.TextAlign = HorizontalAlignment.Right;
            // 
            // btn7
            // 
            btn7.BackColor = SystemColors.MenuHighlight;
            btn7.Font = new Font("Segoe UI", 12F);
            btn7.Location = new Point(12, 68);
            btn7.Name = "btn7";
            btn7.Size = new Size(106, 85);
            btn7.TabIndex = 1;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += OnBtnNumberClick;
            // 
            // btn8
            // 
            btn8.BackColor = SystemColors.MenuHighlight;
            btn8.Font = new Font("Segoe UI", 12F);
            btn8.Location = new Point(124, 68);
            btn8.Name = "btn8";
            btn8.Size = new Size(106, 85);
            btn8.TabIndex = 2;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += OnBtnNumberClick;
            // 
            // btn9
            // 
            btn9.BackColor = SystemColors.MenuHighlight;
            btn9.Font = new Font("Segoe UI", 12F);
            btn9.Location = new Point(236, 68);
            btn9.Name = "btn9";
            btn9.Size = new Size(106, 85);
            btn9.TabIndex = 3;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += OnBtnNumberClick;
            // 
            // btn4
            // 
            btn4.BackColor = SystemColors.MenuHighlight;
            btn4.Font = new Font("Segoe UI", 12F);
            btn4.Location = new Point(12, 159);
            btn4.Name = "btn4";
            btn4.Size = new Size(106, 85);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += OnBtnNumberClick;
            // 
            // btn5
            // 
            btn5.BackColor = SystemColors.MenuHighlight;
            btn5.Font = new Font("Segoe UI", 12F);
            btn5.Location = new Point(124, 159);
            btn5.Name = "btn5";
            btn5.Size = new Size(106, 85);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += OnBtnNumberClick;
            // 
            // btn6
            // 
            btn6.BackColor = SystemColors.MenuHighlight;
            btn6.Font = new Font("Segoe UI", 12F);
            btn6.Location = new Point(236, 159);
            btn6.Name = "btn6";
            btn6.Size = new Size(106, 85);
            btn6.TabIndex = 6;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += OnBtnNumberClick;
            // 
            // btn1
            // 
            btn1.BackColor = SystemColors.MenuHighlight;
            btn1.Font = new Font("Segoe UI", 12F);
            btn1.Location = new Point(12, 250);
            btn1.Name = "btn1";
            btn1.Size = new Size(106, 85);
            btn1.TabIndex = 7;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += OnBtnNumberClick;
            // 
            // btn2
            // 
            btn2.BackColor = SystemColors.MenuHighlight;
            btn2.Font = new Font("Segoe UI", 12F);
            btn2.Location = new Point(124, 250);
            btn2.Name = "btn2";
            btn2.Size = new Size(106, 85);
            btn2.TabIndex = 8;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += OnBtnNumberClick;
            // 
            // btn3
            // 
            btn3.BackColor = SystemColors.MenuHighlight;
            btn3.Font = new Font("Segoe UI", 12F);
            btn3.Location = new Point(236, 250);
            btn3.Name = "btn3";
            btn3.Size = new Size(106, 85);
            btn3.TabIndex = 9;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += OnBtnNumberClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.MediumSpringGreen;
            btnAdd.Font = new Font("Segoe UI", 12F);
            btnAdd.Location = new Point(348, 68);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(106, 85);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += OnBtnOperationClick;
            // 
            // btnMultiplication
            // 
            btnMultiplication.BackColor = Color.MediumSpringGreen;
            btnMultiplication.Font = new Font("Segoe UI", 11F);
            btnMultiplication.Location = new Point(348, 159);
            btnMultiplication.Name = "btnMultiplication";
            btnMultiplication.Size = new Size(106, 85);
            btnMultiplication.TabIndex = 11;
            btnMultiplication.Text = "*";
            btnMultiplication.UseVisualStyleBackColor = false;
            btnMultiplication.Click += OnBtnOperationClick;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Red;
            btnClear.Font = new Font("Segoe UI", 12F);
            btnClear.Location = new Point(460, 250);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(106, 85);
            btnClear.TabIndex = 12;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += OnBtnClearClick;
            // 
            // btnSubstraction
            // 
            btnSubstraction.BackColor = Color.MediumSpringGreen;
            btnSubstraction.Font = new Font("Segoe UI", 12F);
            btnSubstraction.Location = new Point(460, 68);
            btnSubstraction.Name = "btnSubstraction";
            btnSubstraction.Size = new Size(106, 85);
            btnSubstraction.TabIndex = 13;
            btnSubstraction.Text = "-";
            btnSubstraction.UseVisualStyleBackColor = false;
            btnSubstraction.Click += OnBtnOperationClick;
            // 
            // btnDivision
            // 
            btnDivision.BackColor = Color.MediumSpringGreen;
            btnDivision.Font = new Font("Segoe UI", 12F);
            btnDivision.Location = new Point(460, 159);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(106, 85);
            btnDivision.TabIndex = 14;
            btnDivision.Text = "/";
            btnDivision.UseVisualStyleBackColor = false;
            btnDivision.Click += OnBtnOperationClick;
            // 
            // btnResult
            // 
            btnResult.BackColor = Color.MediumSpringGreen;
            btnResult.Font = new Font("Segoe UI", 12F);
            btnResult.Location = new Point(124, 341);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(442, 85);
            btnResult.TabIndex = 15;
            btnResult.Text = "=";
            btnResult.UseVisualStyleBackColor = false;
            btnResult.Click += OnBtnResultClick;
            // 
            // btn0
            // 
            btn0.BackColor = SystemColors.MenuHighlight;
            btn0.Font = new Font("Segoe UI", 12F);
            btn0.Location = new Point(12, 341);
            btn0.Name = "btn0";
            btn0.Size = new Size(106, 85);
            btn0.TabIndex = 16;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += OnBtnNumberClick;
            // 
            // btnComma
            // 
            btnComma.BackColor = Color.MediumSpringGreen;
            btnComma.Font = new Font("Segoe UI", 12F);
            btnComma.Location = new Point(348, 250);
            btnComma.Name = "btnComma";
            btnComma.Size = new Size(106, 85);
            btnComma.TabIndex = 17;
            btnComma.Text = ",";
            btnComma.UseVisualStyleBackColor = false;
            btnComma.Click += OnBtnOperationClick;
            // 
            // Calculator
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(575, 446);
            Controls.Add(btnComma);
            Controls.Add(btn0);
            Controls.Add(btnResult);
            Controls.Add(btnDivision);
            Controls.Add(btnSubstraction);
            Controls.Add(btnClear);
            Controls.Add(btnMultiplication);
            Controls.Add(btnAdd);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(textBox);
            Name = "Calculator";
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnAdd;
        private Button btnMultiplication;
        private Button btnClear;
        private Button btnSubstraction;
        private Button btnDivision;
        private Button btnResult;
        private Button btn0;
        private Button btnComma;
    }
}
