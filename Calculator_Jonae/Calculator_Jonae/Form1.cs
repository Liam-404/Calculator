namespace Calculator_Jonae
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

        }

        private void cmbOperator_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void cmbOperator_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            {
                try
                {
                    double num1 = Convert.ToDouble(txtNumber1.Text);
                    double num2 = Convert.ToDouble(txtNumber2.Text);
                    string op = cmbOperator.Text;
                    double result = 0;

                    switch (op)
                    {
                        case "+":
                            result = num1 + num2;
                            break;
                        case "-":
                            result = num1 - num2;
                            break;
                        case "*":
                            result = num1 * num2;
                            break;
                        case "/":
                            if (num2 != 0)
                                result = num1 / num2;
                            else
                            {
                                MessageBox.Show("Cannot divide by zero!");
                                return;
                            }
                            break;
                        default:
                            MessageBox.Show("Please select an operator.");
                            return;
                    }

                    lblResult.Text = "Result: " + result.ToString();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter valid numbers.");
                }
            }
        }
    }
}
