namespace Lab6_WinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnGuess;
        private System.Windows.Forms.Button btnArray;
        private System.Windows.Forms.Button btnSnake;
        private System.Windows.Forms.Button btnAuthor;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnGuess = new System.Windows.Forms.Button();
            this.btnArray = new System.Windows.Forms.Button();
            this.btnSnake = new System.Windows.Forms.Button();
            this.btnAuthor = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnGuess
            // 
            this.btnGuess.Location = new System.Drawing.Point(284, 150);
            this.btnGuess.Name = "btnGuess";
            this.btnGuess.Size = new System.Drawing.Size(214, 91);
            this.btnGuess.TabIndex = 0;
            this.btnGuess.Text = "Отгадай ответ";
            this.btnGuess.Click += new System.EventHandler(this.btnGuess_Click);
            // 
            // btnArray
            // 
            this.btnArray.Location = new System.Drawing.Point(284, 34);
            this.btnArray.Name = "btnArray";
            this.btnArray.Size = new System.Drawing.Size(214, 91);
            this.btnArray.TabIndex = 1;
            this.btnArray.Text = "Массивы";
            this.btnArray.Click += new System.EventHandler(this.btnArray_Click);
            // 
            // btnSnake
            // 
            this.btnSnake.Location = new System.Drawing.Point(284, 269);
            this.btnSnake.Name = "btnSnake";
            this.btnSnake.Size = new System.Drawing.Size(214, 91);
            this.btnSnake.TabIndex = 2;
            this.btnSnake.Text = "Игра";
            this.btnSnake.Click += new System.EventHandler(this.btnSnake_Click);
            // 
            // btnAuthor
            // 
            this.btnAuthor.Location = new System.Drawing.Point(284, 389);
            this.btnAuthor.Name = "btnAuthor";
            this.btnAuthor.Size = new System.Drawing.Size(214, 91);
            this.btnAuthor.TabIndex = 3;
            this.btnAuthor.Text = "Об авторе";
            this.btnAuthor.Click += new System.EventHandler(this.btnAuthor_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(284, 505);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(214, 82);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Выход";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(818, 658);
            this.Controls.Add(this.btnGuess);
            this.Controls.Add(this.btnArray);
            this.Controls.Add(this.btnSnake);
            this.Controls.Add(this.btnAuthor);
            this.Controls.Add(this.btnExit);
            this.Name = "MainForm";
            this.Text = "Главное меню";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.ResumeLayout(false);

        }
    }
}
