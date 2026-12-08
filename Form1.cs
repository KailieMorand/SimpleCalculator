namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string path = System.IO.Path.Combine(
                AppContext.BaseDirectory, "Help.txt");
            if (System.IO.File.Exists(path))
                MessageBox.Show(System.IO.File.ReadAllText(path));
            else
                MessageBox.Show("Help.txt is missing.");
        }

        private void subtractButton_Click(object sender, EventArgs e)
        {
            double firstNumber;
            double secondNumber;

            if (double.TryParse(firstNumTextBox.Text, out firstNumber) == false ||
                double.TryParse(secondNumTextBox.Text, out secondNumber) == false)
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            double result = firstNumber - secondNumber;

            resultTextBox.Text = "Result: " + result;
        }


        private void addButton_Click(object sender, EventArgs e)
        {
            double firstNumber;
            double secondNumber;

            if (double.TryParse(firstNumTextBox.Text, out firstNumber) == false ||
                double.TryParse(secondNumTextBox.Text, out secondNumber) == false)
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            double result = firstNumber + secondNumber;

            resultTextBox.Text = "Result: " + result;
        }


        private void multiplyButton_Click(object sender, EventArgs e)
        {
            double firstNumber;
            double secondNumber;

            if (double.TryParse(firstNumTextBox.Text, out firstNumber) == false ||
                double.TryParse(secondNumTextBox.Text, out secondNumber) == false)
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            double result = firstNumber * secondNumber;

            resultTextBox.Text = "Result: " + result;
        }

        private void divideButton_Click(object sender, EventArgs e)
        {
            double firstNumber;
            double secondNumber;

            if (double.TryParse(firstNumTextBox.Text, out firstNumber) == false ||
                double.TryParse(secondNumTextBox.Text, out secondNumber) == false)
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            if (secondNumber == 0)
            {
                MessageBox.Show("Cannot divide by zero.");
                return;
            }

            if (firstNumber == 0)
            {
                MessageBox.Show("Cannot divide by zero.");
                return;
            }


            double result = firstNumber / secondNumber;

            resultTextBox.Text = "Result: " + result;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void firstNumTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
