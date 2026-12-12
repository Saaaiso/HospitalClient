namespace HospitalClient.Forms.Reports
{
    partial class WardLoadChartForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnExport = new Button();
            dgvLoad = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoad).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnExport);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 75);
            panel1.TabIndex = 0;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(12, 12);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(128, 47);
            btnExport.TabIndex = 0;
            btnExport.Text = "Сохранить в файл";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // dgvLoad
            // 
            dgvLoad.AllowUserToAddRows = false;
            dgvLoad.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoad.Dock = DockStyle.Fill;
            dgvLoad.Name = "dgvLoad";
            dgvLoad.ReadOnly = true;
            dgvLoad.RowHeadersWidth = 51;
            dgvLoad.Size = new Size(800, 375);
            dgvLoad.TabIndex = 1;
            // 
            // WardLoadChartForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvLoad);
            Controls.Add(panel1);
            Name = "WardLoadChartForm";
            Text = "WardLoadChartForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnExport;
        private DataGridView dgvLoad;
    }
}