namespace HospitalClient.Forms.Magazine
{
    partial class PeopleEditForm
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
            btnCancel = new Button();
            btnSave = new Button();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtFatherName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbDiagnosis = new ComboBox();
            cmbWards = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(38, 345);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(273, 29);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(38, 300);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(273, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(12, 50);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(137, 27);
            txtFirstName.TabIndex = 2;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(171, 50);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(140, 27);
            txtLastName.TabIndex = 3;
            // 
            // txtFatherName
            // 
            txtFatherName.Location = new Point(12, 105);
            txtFatherName.Name = "txtFatherName";
            txtFatherName.Size = new Size(299, 27);
            txtFatherName.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 5;
            label1.Text = "Имя";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(171, 27);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 6;
            label2.Text = "Фамилия";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 82);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 7;
            label3.Text = "Отчество";
            // 
            // cmbDiagnosis
            // 
            cmbDiagnosis.FormattingEnabled = true;
            cmbDiagnosis.Location = new Point(12, 164);
            cmbDiagnosis.Name = "cmbDiagnosis";
            cmbDiagnosis.Size = new Size(299, 28);
            cmbDiagnosis.TabIndex = 8;
            cmbDiagnosis.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // cmbWards
            // 
            cmbWards.FormattingEnabled = true;
            cmbWards.Location = new Point(12, 230);
            cmbWards.Name = "cmbWards";
            cmbWards.Size = new Size(299, 28);
            cmbWards.TabIndex = 9;
            cmbWards.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 141);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 10;
            label4.Text = "Диагноз";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 207);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 11;
            label5.Text = "Палата";
            // 
            // PeopleEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(343, 386);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cmbWards);
            Controls.Add(cmbDiagnosis);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtFatherName);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "PeopleEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "PeopleEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnSave;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtFatherName;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cmbDiagnosis;
        private ComboBox cmbWards;
        private Label label4;
        private Label label5;
    }
}