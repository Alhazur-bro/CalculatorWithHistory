namespace CalculatorWithHistory
{
    partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelHistory = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.labelHistory.AutoSize = true;
            this.labelHistory.Location = new System.Drawing.Point(30, 30);
            this.labelHistory.Text = "Последний результат:";

            this.ClientSize = new System.Drawing.Size(300, 120);
            this.Controls.Add(this.labelHistory);
            this.Text = "History";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
