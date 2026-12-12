namespace HospitalClient.Forms.Directories
{
    partial class WardsForm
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
            panel1 = new FlowLayoutPanel();
            btnDelete = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            dgvWards = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWards).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnDelete);
            panel1.AutoSize = true;
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.Dock = DockStyle.Top;
            panel1.FlowDirection = FlowDirection.LeftToRight;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(8);
            panel1.TabIndex = 0;
            panel1.WrapContents = true;
            // 
            // btnDelete
            // 
            btnDelete.Margin = new Padding(4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Margin = new Padding(4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // dgvWards
            // 
            dgvWards.AllowUserToAddRows = false;
            dgvWards.MultiSelect = false;
            dgvWards.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWards.RowHeadersVisible = false;
            dgvWards.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWards.Dock = DockStyle.Fill;
            dgvWards.Location = new Point(0, 44);
            dgvWards.Name = "dgvWards";
            dgvWards.ReadOnly = true;
            dgvWards.RowHeadersWidth = 51;
            dgvWards.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWards.Size = new Size(800, 400);
            dgvWards.TabIndex = 1;
            // 
            // WardsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvWards);
            Controls.Add(panel1);
            Name = "WardsForm";
            Text = "WardsForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWards).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel panel1;
        private Button btnDelete;
        private Button btnAdd;
        private Button btnEdit;
        private DataGridView dgvWards;
    }
}