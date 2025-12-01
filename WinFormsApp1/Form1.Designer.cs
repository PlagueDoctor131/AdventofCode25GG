namespace WinFormsApp1
{
    partial class Form1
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
            inputTxtBox = new TextBox();
            solveBtn = new Button();
            label1 = new Label();
            resultTxtBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            Password2Box = new TextBox();
            SuspendLayout();
            // 
            // inputTxtBox
            // 
            inputTxtBox.Location = new Point(0, 0);
            inputTxtBox.Multiline = true;
            inputTxtBox.Name = "inputTxtBox";
            inputTxtBox.ScrollBars = ScrollBars.Vertical;
            inputTxtBox.Size = new Size(250, 250);
            inputTxtBox.TabIndex = 0;
            // 
            // solveBtn
            // 
            solveBtn.Location = new Point(71, 281);
            solveBtn.Name = "solveBtn";
            solveBtn.Size = new Size(75, 23);
            solveBtn.TabIndex = 1;
            solveBtn.Text = "Solve";
            solveBtn.UseVisualStyleBackColor = true;
            solveBtn.Click += solveBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 253);
            label1.Name = "label1";
            label1.Size = new Size(143, 15);
            label1.TabIndex = 2;
            label1.Text = "Please input solution here";
            // 
            // resultTxtBox
            // 
            resultTxtBox.Location = new Point(262, 27);
            resultTxtBox.Name = "resultTxtBox";
            resultTxtBox.ReadOnly = true;
            resultTxtBox.Size = new Size(100, 23);
            resultTxtBox.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(262, 9);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 5;
            label2.Text = "Password 1 is:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(262, 63);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 6;
            label3.Text = "Password 2 is:";
            // 
            // Password2Box
            // 
            Password2Box.Location = new Point(262, 81);
            Password2Box.Name = "Password2Box";
            Password2Box.ReadOnly = true;
            Password2Box.Size = new Size(100, 23);
            Password2Box.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Password2Box);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(resultTxtBox);
            Controls.Add(label1);
            Controls.Add(solveBtn);
            Controls.Add(inputTxtBox);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox inputTxtBox;
        private Button solveBtn;
        private Label label1;
        private TextBox resultTxtBox;
        private Label label2;
        private Label label3;
        private TextBox Password2Box;
    }
}
