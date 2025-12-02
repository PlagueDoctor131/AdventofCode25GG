namespace WinFormsApp1
{
    partial class Day2Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            inputTxtBox = new TextBox();
            submitBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            part2TxtBox = new TextBox();
            part1TxtBox = new TextBox();
            SuspendLayout();
            // 
            // inputTxtBox
            // 
            inputTxtBox.Location = new Point(0, 0);
            inputTxtBox.Multiline = true;
            inputTxtBox.Name = "inputTxtBox";
            inputTxtBox.Size = new Size(339, 113);
            inputTxtBox.TabIndex = 0;
            // 
            // submitBtn
            // 
            submitBtn.Location = new Point(121, 119);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(75, 23);
            submitBtn.TabIndex = 1;
            submitBtn.Text = "Solve";
            submitBtn.UseVisualStyleBackColor = true;
            submitBtn.Click += submitBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(374, 92);
            label1.Name = "label1";
            label1.Size = new Size(37, 15);
            label1.TabIndex = 2;
            label1.Text = "Part 2";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(374, 9);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 3;
            label2.Text = "Part 1";
            // 
            // part2TxtBox
            // 
            part2TxtBox.Location = new Point(345, 66);
            part2TxtBox.Name = "part2TxtBox";
            part2TxtBox.ReadOnly = true;
            part2TxtBox.Size = new Size(100, 23);
            part2TxtBox.TabIndex = 4;
            // 
            // part1TxtBox
            // 
            part1TxtBox.Location = new Point(345, 23);
            part1TxtBox.Name = "part1TxtBox";
            part1TxtBox.ReadOnly = true;
            part1TxtBox.Size = new Size(100, 23);
            part1TxtBox.TabIndex = 5;
            // 
            // Day2Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(part1TxtBox);
            Controls.Add(part2TxtBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(submitBtn);
            Controls.Add(inputTxtBox);
            Name = "Day2Form";
            Text = "Day2Form";
            Load += Day2Form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox inputTxtBox;
        private Button submitBtn;
        private Label label1;
        private Label label2;
        private TextBox part2TxtBox;
        private TextBox part1TxtBox;
    }
}