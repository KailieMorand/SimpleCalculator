namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
