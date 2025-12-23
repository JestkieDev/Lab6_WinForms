namespace Lab6_WinForms
{
    partial class AuthorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAuthor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAuthor = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblAuthor
            // 
            this.lblAuthor.Location = new System.Drawing.Point(20, 20);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(485, 262);
            this.lblAuthor.TabIndex = 0;
            // 
            // AuthorForm
            // 
            this.ClientSize = new System.Drawing.Size(540, 326);
            this.Controls.Add(this.lblAuthor);
            this.Name = "AuthorForm";
            this.Text = "Об авторе";
            this.ResumeLayout(false);

        }
    }
}
