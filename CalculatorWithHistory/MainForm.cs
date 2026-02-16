using System;
using System.Windows.Forms;

namespace CalculatorWithHistory
{
    public partial class MainForm : Form
    {
        private string operation = "";
        private double result = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            operation = "+";
        }

        private void buttonMinus_Click(object sender, EventArgs e)
        {
            operation = "-";
        }

        private void buttonMultiply_Click(object sender, EventArgs e)
        {
            operation = "*";
        }

        private void buttonDivide_Click(object sender, EventArgs e)
        {
            operation = "/";
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double first = double.Parse(textBoxFirst.Text);
                double second = double.Parse(textBoxSecond.Text);

                result = CalcModule.Calculate(first, second, operation);

                textBoxResult.Text = result.ToString();

                HistoryForm history = new HistoryForm(result);
                history.Show();
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Введите корректные числовые значения.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
