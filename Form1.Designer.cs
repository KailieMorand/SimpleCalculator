namespace SimpleCalculator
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
            addButton = new Button();
            subtractButton = new Button();
            firstNum = new Label();
            secondNum = new Label();
            firstNumTextBox = new TextBox();
            resultTextBox = new TextBox();
            secondNumTextBox = new TextBox();
            SuspendLayout();
            // 
            // addButton
            // 
            addButton.Location = new Point(317, 185);
            addButton.Name = "addButton";
            addButton.Size = new Size(94, 85);
            addButton.TabIndex = 0;
            addButton.Text = "Add (+)";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // subtractButton
            // 
            subtractButton.Location = new Point(441, 185);
            subtractButton.Name = "subtractButton";
            subtractButton.Size = new Size(94, 85);
            subtractButton.TabIndex = 1;
            subtractButton.Text = "Subtract (-)";
            subtractButton.UseVisualStyleBackColor = true;
            subtractButton.Click += subtractButton_Click;
            // 
            // firstNum
            // 
            firstNum.AutoSize = true;
            firstNum.BorderStyle = BorderStyle.FixedSingle;
            firstNum.Location = new Point(46, 154);
            firstNum.Name = "firstNum";
            firstNum.Size = new Size(96, 22);
            firstNum.TabIndex = 3;
            firstNum.Text = "First Number";
            // 
            // secondNum
            // 
            secondNum.AutoSize = true;
            secondNum.BorderStyle = BorderStyle.FixedSingle;
            secondNum.Location = new Point(33, 263);
            secondNum.Name = "secondNum";
            secondNum.Size = new Size(118, 22);
            secondNum.TabIndex = 4;
            secondNum.Text = "Second Number";
            // 
            // firstNumTextBox
            // 
            firstNumTextBox.Location = new Point(33, 199);
            firstNumTextBox.Name = "firstNumTextBox";
            firstNumTextBox.Size = new Size(125, 27);
            firstNumTextBox.TabIndex = 5;
            // 
            // resultTextBox
            // 
            resultTextBox.Location = new Point(360, 360);
            resultTextBox.Name = "resultTextBox";
            resultTextBox.Size = new Size(125, 27);
            resultTextBox.TabIndex = 6;
            resultTextBox.TextChanged += textBox2_TextChanged;
            // 
            // secondNumTextBox
            // 
            secondNumTextBox.Location = new Point(33, 310);
            secondNumTextBox.Name = "secondNumTextBox";
            secondNumTextBox.Size = new Size(125, 27);
            secondNumTextBox.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(secondNumTextBox);
            Controls.Add(resultTextBox);
            Controls.Add(firstNumTextBox);
            Controls.Add(secondNum);
            Controls.Add(firstNum);
            Controls.Add(subtractButton);
            Controls.Add(addButton);
            Name = "Form1";
            Text = "SimpleCalculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button addButton;
        private Button subtractButton;
        private Label firstNum;
        private Label secondNum;
        private TextBox firstNumTextBox;
        private TextBox resultTextBox;
        private TextBox secondNumTextBox;
    }
}
