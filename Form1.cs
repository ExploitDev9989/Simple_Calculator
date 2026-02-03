using System.Numerics;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        private ICalculator calculator = new Calculator();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {}
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string txt1 = txtNum1.Text;
            int number1;
            // validating first input to make sure its a number
            if (!int.TryParse(txt1, out number1))
            {
                MessageBox.Show("Please enter a valid number in the first input box.");
                return;
            }

            string txt2 = txtNum2.Text;
            int number2;
            if (!int.TryParse(txt2, out number2))
            {
                MessageBox.Show("Please enter a valid number in the first input box.");
                return;
            }
            int result = calculator.Add(number1, number2);
            txtResult.Text = result.ToString();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            string txt1 = txtNum1.Text;
            int number1;
            if (!int.TryParse(txt1, out number1))
            {
                MessageBox.Show("Please enter a valid number in the first input box.");
                return;
            }
            string txt2 = txtNum2.Text;
            int number2;
            if (!int.TryParse(txt2, out number2))
            {
                MessageBox.Show("Please enter a valid number in the first input box.");
                return;
            }
            int result = calculator.Sub(number1, number2);
            txtResult.Text = result.ToString();

        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            string txt1 = txtNum1.Text;
            int number1;
            if (!int.TryParse(txt1, out number1))
            {
                MessageBox.Show("Please enter a valid number in the first input box.");
                return;
            }
            string txt2 = txtNum2.Text;
            int number2;
            if (!int.TryParse(txt2, out number2))
            {
                MessageBox.Show("Please enter a valid number in the first input box.");
                return;
            }
            int result = calculator.Mul(number1, number2);
            txtResult.Text = result.ToString();
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            string txt1 = txtNum1.Text;
            int number1;
            if (!int.TryParse(txt1, out number1))
            {
                MessageBox.Show("Please enter a valid number in the first input box.");
                return;
            }
            string txt2 = txtNum2.Text;
            int number2;
            if (!int.TryParse(txt2, out number2))
            {
                MessageBox.Show("Please enter a valid number in the first input box.");
                return;
            }
            else if (number2 == 0)
            {
                MessageBox.Show("Denominator cannot be zero. Please enter a valid number in the second input box.");
                return;
            }
            int result = calculator.Div(number1, number2);
            txtResult.Text = result.ToString();
        }
    }
}
