using System.Windows.Forms;

namespace CalculatorWithHistory
{
    public partial class HistoryForm : Form
    {
        public HistoryForm(double result)
        {
            InitializeComponent();
            labelHistory.Text = "Последний результат: " + result.ToString();
        }
    }
}
