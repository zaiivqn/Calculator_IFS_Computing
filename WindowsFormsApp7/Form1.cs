using System;
using System.Windows.Forms;

namespace WindowsFormsApp7
{
    public partial class Form1 : Form
    {
        double firstNum = 0;
        string operation = "";
        bool isOperatorClicked = false;

        public Form1()
        {
            InitializeComponent();
        }

        // --- NUMBER BUTTONS (0–9) ---
        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (isOperatorClicked)
                richTextBox1.Clear();

            isOperatorClicked = false;
            richTextBox1.Text += btn.Text;
        }

        // --- DECIMAL (.) ---
        private void btnDot_Click(object sender, EventArgs e)
        {
            if (!richTextBox1.Text.Contains("."))
                richTextBox1.Text += ".";
        }

        // --- OPERATORS (+ - * ÷ %) ---
        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (richTextBox1.Text != "")
            {
                firstNum = Double.Parse(richTextBox1.Text);
                operation = btn.Text; // store operator
                isOperatorClicked = true;
            }
        }

        // --- EQUAL (=) ---
        private void btnEqual_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "") return;

            double secondNum = Double.Parse(richTextBox1.Text);
            double result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNum + secondNum;
                    break;

                case "-":
                    result = firstNum - secondNum;
                    break;

                case "*":
                    result = firstNum * secondNum;
                    break;

                case "÷":
                    if (secondNum != 0)
                        result = firstNum / secondNum;
                    else
                    {
                        MessageBox.Show("Cannot divide by zero");
                        return;
                    }
                    break;

                case "%":
                    result = firstNum % secondNum;
                    break;
            }

            richTextBox1.Text = result.ToString();
        }

        // --- CLEAR (AC) ---
        private void btnAC_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            firstNum = 0;
            operation = "";
        }

        // --- BACKSPACE (←) ---
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text.Length > 0)
                richTextBox1.Text = richTextBox1.Text.Remove(richTextBox1.Text.Length - 1);
        }
    }
}