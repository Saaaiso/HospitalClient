namespace HospitalClient.Forms
{
    partial class WardEditForm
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
            lblName = new Label();
            txtName = new TextBox();
            lblMax = new Label();
            numMax = new NumericUpDown();
            btnSave = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)numMax).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(98, 26);
            lblName.Name = "lblName";
            lblName.Size = new Size(131, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Название палаты";
            // 
            // txtName
            // 
            txtName.Location = new Point(98, 49);
            txtName.MaxLength = 50;
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 27);
            txtName.TabIndex = 1;
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(98, 89);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(100, 20);
            lblMax.TabIndex = 2;
            lblMax.Text = "Вместимость";
            lblMax.Click += label2_Click;
            // 
            // numMax
            // 
            numMax.Location = new Point(98, 112);
            numMax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMax.Name = "numMax";
            numMax.Size = new Size(150, 27);
            numMax.TabIndex = 3;
            numMax.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numMax.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(36, 145);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 4;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(223, 145);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(94, 29);
            btnClose.TabIndex = 5;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // WardEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(359, 186);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(numMax);
            Controls.Add(lblMax);
            Controls.Add(txtName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "WardEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "WardEditForm";
            Load += WardEditForm_Load;
            ((System.ComponentModel.ISupportInitialize)numMax).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblMax;
        private NumericUpDown numMax;
        private Button btnSave;
        private Button btnClose;
    }
}