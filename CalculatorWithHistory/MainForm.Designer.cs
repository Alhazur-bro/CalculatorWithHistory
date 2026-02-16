namespace CalculatorWithHistory
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox textBoxFirst;
        private System.Windows.Forms.TextBox textBoxSecond;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonPlus;
        private System.Windows.Forms.Button buttonMinus;
        private System.Windows.Forms.Button buttonMultiply;
        private System.Windows.Forms.Button buttonDivide;
        private System.Windows.Forms.Button buttonCalculate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxFirst = new System.Windows.Forms.TextBox();
            this.textBoxSecond = new System.Windows.Forms.TextBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonPlus = new System.Windows.Forms.Button();
            this.buttonMinus = new System.Windows.Forms.Button();
            this.buttonMultiply = new System.Windows.Forms.Button();
            this.buttonDivide = new System.Windows.Forms.Button();
            this.buttonCalculate = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.textBoxFirst.Location = new System.Drawing.Point(30, 20);
            this.textBoxSecond.Location = new System.Drawing.Point(30, 60);
            this.textBoxResult.Location = new System.Drawing.Point(30, 100);
            this.textBoxResult.ReadOnly = true;

            this.buttonPlus.Location = new System.Drawing.Point(170, 20);
            this.buttonPlus.Text = "+";
            this.buttonPlus.Click += new System.EventHandler(this.buttonPlus_Click);

            this.buttonMinus.Location = new System.Drawing.Point(230, 20);
            this.buttonMinus.Text = "-";
            this.buttonMinus.Click += new System.EventHandler(this.buttonMinus_Click);

            this.buttonMultiply.Location = new System.Drawing.Point(170, 60);
            this.buttonMultiply.Text = "*";
            this.buttonMultiply.Click += new System.EventHandler(this.buttonMultiply_Click);

            this.buttonDivide.Location = new System.Drawing.Point(230, 60);
            this.buttonDivide.Text = "/";
            this.buttonDivide.Click += new System.EventHandler(this.buttonDivide_Click);

            this.buttonCalculate.Location = new System.Drawing.Point(30, 140);
            this.buttonCalculate.Size = new System.Drawing.Size(250, 35);
            this.buttonCalculate.Text = "=";
            this.buttonCalculate.Click += new System.EventHandler(this.buttonCalculate_Click);

            this.ClientSize = new System.Drawing.Size(320, 200);
            this.Controls.Add(this.textBoxFirst);
            this.Controls.Add(this.textBoxSecond);
            this.Controls.Add(this.textBoxResult);
            this.Controls.Add(this.buttonPlus);
            this.Controls.Add(this.buttonMinus);
            this.Controls.Add(this.buttonMultiply);
            this.Controls.Add(this.buttonDivide);
            this.Controls.Add(this.buttonCalculate);
            this.Text = "Calculator";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
