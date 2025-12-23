using System.Windows.Forms;

namespace Lab6_WinForms
{
    partial class ArrayForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtSize;
        private Button btnCreate;
        private Button btnSort;
        private Button btnStats;
        private DataGridView dataGridView1;
        private Label lblInfo;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtSize = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblInfo = new System.Windows.Forms.Label();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // txtSize
            this.txtSize.Location = new System.Drawing.Point(20, 20);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(120, 22);
            this.txtSize.TabIndex = 0;

            // btnCreate
            this.btnCreate.Location = new System.Drawing.Point(150, 19);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(130, 23);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "Создать массив";
            this.btnCreate.UseVisualStyleBackColor = true;

            // btnSort
            this.btnSort.Location = new System.Drawing.Point(20, 55);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(200, 23);
            this.btnSort.TabIndex = 2;
            this.btnSort.Text = "Сортировка и сравнение";
            this.btnSort.UseVisualStyleBackColor = true;

            // btnStats
            this.btnStats.Location = new System.Drawing.Point(230, 55);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(210, 23);
            this.btnStats.TabIndex = 3;
            this.btnStats.Text = "Статистика";
            this.btnStats.UseVisualStyleBackColor = true;

            // dataGridView1
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] {
                this.dataGridViewTextBoxColumn1 });
            this.dataGridView1.Location = new System.Drawing.Point(20, 100);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(420, 400);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ReadOnly = false;

            // lblInfo
            this.lblInfo.Location = new System.Drawing.Point(20, 520);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(420, 30);
            this.lblInfo.TabIndex = 5;
            this.lblInfo.Text = "Информация";

            // dataGridViewTextBoxColumn1
            this.dataGridViewTextBoxColumn1.HeaderText = "Значение";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 120;

            // ArrayForm
            this.ClientSize = new System.Drawing.Size(460, 570);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblInfo);
            this.Name = "ArrayForm";
            this.Text = "Работа с одномерными массивами";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
