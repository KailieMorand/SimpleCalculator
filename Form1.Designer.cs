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
            multiplyButton = new Button();
            divideButton = new Button();
            SuspendLayout();
            // 
            // addButton
            // 
            addButton.BackColor = Color.LavenderBlush;
            addButton.Font = new Font("Footlight MT Light", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addButton.ForeColor = Color.MediumOrchid;
            addButton.Location = new Point(104, 271);
            addButton.Name = "addButton";
            addButton.Size = new Size(139, 66);
            addButton.TabIndex = 0;
            addButton.Text = "Add (+)";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // subtractButton
            // 
            subtractButton.BackColor = Color.LavenderBlush;
            subtractButton.Font = new Font("Footlight MT Light", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subtractButton.ForeColor = Color.MediumOrchid;
            subtractButton.Location = new Point(249, 271);
            subtractButton.Name = "subtractButton";
            subtractButton.Size = new Size(139, 66);
            subtractButton.TabIndex = 1;
            subtractButton.Text = "Subtract (-)";
            subtractButton.UseVisualStyleBackColor = false;
            subtractButton.Click += subtractButton_Click;
            // 
            // firstNum
            // 
            firstNum.BackColor = Color.Thistle;
            firstNum.BorderStyle = BorderStyle.FixedSingle;
            firstNum.Font = new Font("Footlight MT Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            firstNum.ForeColor = Color.DarkMagenta;
            firstNum.Location = new Point(100, 100);
            firstNum.Name = "firstNum";
            firstNum.Size = new Size(250, 50);
            firstNum.TabIndex = 3;
            firstNum.Text = "First Number";
            firstNum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // secondNum
            // 
            secondNum.BackColor = Color.Thistle;
            secondNum.BorderStyle = BorderStyle.FixedSingle;
            secondNum.Font = new Font("Footlight MT Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            secondNum.ForeColor = Color.DarkMagenta;
            secondNum.Location = new Point(450, 100);
            secondNum.Name = "secondNum";
            secondNum.Size = new Size(250, 50);
            secondNum.TabIndex = 4;
            secondNum.Text = "Second Number";
            secondNum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // firstNumTextBox
            // 
            firstNumTextBox.BackColor = Color.AliceBlue;
            firstNumTextBox.Font = new Font("Footlight MT Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            firstNumTextBox.ForeColor = Color.BlueViolet;
            firstNumTextBox.Location = new Point(162, 153);
            firstNumTextBox.Name = "firstNumTextBox";
            firstNumTextBox.Size = new Size(125, 42);
            firstNumTextBox.TabIndex = 5;
            firstNumTextBox.TextAlign = HorizontalAlignment.Center;
            firstNumTextBox.TextChanged += firstNumTextBox_TextChanged;
            // 
            // resultTextBox
            // 
            resultTextBox.BackColor = Color.AliceBlue;
            resultTextBox.Font = new Font("Footlight MT Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resultTextBox.ForeColor = Color.BlueViolet;
            resultTextBox.Location = new Point(249, 379);
            resultTextBox.Name = "resultTextBox";
            resultTextBox.Size = new Size(284, 42);
            resultTextBox.TabIndex = 6;
            resultTextBox.TextAlign = HorizontalAlignment.Center;
            resultTextBox.TextChanged += textBox2_TextChanged;
            // 
            // secondNumTextBox
            // 
            secondNumTextBox.BackColor = Color.AliceBlue;
            secondNumTextBox.Font = new Font("Footlight MT Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            secondNumTextBox.ForeColor = Color.BlueViolet;
            secondNumTextBox.Location = new Point(515, 153);
            secondNumTextBox.Name = "secondNumTextBox";
            secondNumTextBox.Size = new Size(125, 42);
            secondNumTextBox.TabIndex = 7;
            secondNumTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // multiplyButton
            // 
            multiplyButton.BackColor = Color.LavenderBlush;
            multiplyButton.Font = new Font("Footlight MT Light", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            multiplyButton.ForeColor = Color.MediumOrchid;
            multiplyButton.Location = new Point(394, 271);
            multiplyButton.Name = "multiplyButton";
            multiplyButton.Size = new Size(139, 66);
            multiplyButton.TabIndex = 8;
            multiplyButton.Text = "Multiply (x)";
            multiplyButton.UseVisualStyleBackColor = false;
            multiplyButton.Click += multiplyButton_Click;
            // 
            // divideButton
            // 
            divideButton.BackColor = Color.LavenderBlush;
            divideButton.Font = new Font("Footlight MT Light", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            divideButton.ForeColor = Color.MediumOrchid;
            divideButton.Location = new Point(539, 271);
            divideButton.Name = "divideButton";
            divideButton.Size = new Size(139, 66);
            divideButton.TabIndex = 9;
            divideButton.Text = "Divide (/)";
            divideButton.UseVisualStyleBackColor = false;
            divideButton.Click += divideButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(800, 450);
            Controls.Add(divideButton);
            Controls.Add(multiplyButton);
            Controls.Add(secondNumTextBox);
            Controls.Add(resultTextBox);
            Controls.Add(firstNumTextBox);
            Controls.Add(secondNum);
            Controls.Add(firstNum);
            Controls.Add(subtractButton);
            Controls.Add(addButton);
            Name = "Form1";
            Text = "SimpleCalculator";
            Load += Form1_Load;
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
        private Button multiplyButton;
        private Button divideButton;
    }
}
