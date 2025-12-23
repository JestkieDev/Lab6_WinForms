namespace Lab6_WinForms
{
    partial class GuessForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtAnswer;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.NumericUpDown numAttempts;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtAnswer = new System.Windows.Forms.TextBox();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.numAttempts = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numAttempts)).BeginInit();
            this.SuspendLayout();
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(30, 30);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(100, 22);
            this.txtA.TabIndex = 0;
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(160, 30);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(100, 22);
            this.txtB.TabIndex = 1;
            // 
            // txtAnswer
            // 
            this.txtAnswer.Enabled = false;
            this.txtAnswer.Location = new System.Drawing.Point(87, 143);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.Size = new System.Drawing.Size(120, 22);
            this.txtAnswer.TabIndex = 2;
            // 
            // lblFormula
            // 
            this.lblFormula.Location = new System.Drawing.Point(30, 190);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Size = new System.Drawing.Size(350, 23);
            this.lblFormula.TabIndex = 6;
            // 
            // lblAttempts
            // 
            this.lblAttempts.Location = new System.Drawing.Point(30, 220);
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Size = new System.Drawing.Size(200, 23);
            this.lblAttempts.TabIndex = 7;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(155, 182);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(105, 39);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "Начать";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Enabled = false;
            this.btnCheck.Location = new System.Drawing.Point(33, 182);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(98, 39);
            this.btnCheck.TabIndex = 5;
            this.btnCheck.Text = "Проверить";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // numAttempts
            // 
            this.numAttempts.Location = new System.Drawing.Point(87, 89);
            this.numAttempts.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numAttempts.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAttempts.Name = "numAttempts";
            this.numAttempts.Size = new System.Drawing.Size(120, 22);
            this.numAttempts.TabIndex = 3;
            this.numAttempts.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numAttempts.ValueChanged += new System.EventHandler(this.numAttempts_ValueChanged);
            // 
            // GuessForm
            // 
            this.ClientSize = new System.Drawing.Size(301, 286);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.txtAnswer);
            this.Controls.Add(this.numAttempts);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.lblFormula);
            this.Controls.Add(this.lblAttempts);
            this.Name = "GuessForm";
            this.Text = "Отгадай ответ";
            ((System.ComponentModel.ISupportInitialize)(this.numAttempts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
