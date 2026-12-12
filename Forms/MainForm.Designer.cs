namespace HospitalClient
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            menuDirectories = new ToolStripMenuItem();
            menuWards = new ToolStripMenuItem();
            menuDiagnosis = new ToolStripMenuItem();
            журналыToolStripMenuItem = new ToolStripMenuItem();
            menuPeople = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            отчетПоБольнымToolStripMenuItem = new ToolStripMenuItem();
            загрузкаПалатToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuDirectories, журналыToolStripMenuItem, отчетыToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuDirectories
            // 
            menuDirectories.DropDownItems.AddRange(new ToolStripItem[] { menuWards, menuDiagnosis });
            menuDirectories.Name = "menuDirectories";
            menuDirectories.Size = new Size(117, 24);
            menuDirectories.Text = "Справочники";
            menuDirectories.Click += menuWards_Click;
            // 
            // menuWards
            // 
            menuWards.Name = "menuWards";
            menuWards.Size = new Size(161, 26);
            menuWards.Text = "Палаты";
            menuWards.Click += menuWards_Click_1;
            // 
            // menuDiagnosis
            // 
            menuDiagnosis.Name = "menuDiagnosis";
            menuDiagnosis.Size = new Size(161, 26);
            menuDiagnosis.Text = "Диагнозы";
            menuDiagnosis.Click += menuDiagnosis_Click;
            // 
            // журналыToolStripMenuItem
            // 
            журналыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuPeople });
            журналыToolStripMenuItem.Name = "журналыToolStripMenuItem";
            журналыToolStripMenuItem.Size = new Size(88, 24);
            журналыToolStripMenuItem.Text = "Журналы";
            // 
            // menuPeople
            // 
            menuPeople.Name = "menuPeople";
            menuPeople.Size = new Size(163, 26);
            menuPeople.Text = "Пациенты";
            menuPeople.Click += menuPeople_Click;
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { отчетПоБольнымToolStripMenuItem, загрузкаПалатToolStripMenuItem });
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(73, 24);
            отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // отчетПоБольнымToolStripMenuItem
            // 
            отчетПоБольнымToolStripMenuItem.Name = "отчетПоБольнымToolStripMenuItem";
            отчетПоБольнымToolStripMenuItem.Size = new Size(222, 26);
            отчетПоБольнымToolStripMenuItem.Text = "Отчет по больным";
            отчетПоБольнымToolStripMenuItem.Click += menuPatientsReport_Click;
            // 
            // загрузкаПалатToolStripMenuItem
            // 
            загрузкаПалатToolStripMenuItem.Name = "загрузкаПалатToolStripMenuItem";
            загрузкаПалатToolStripMenuItem.Size = new Size(222, 26);
            загрузкаПалатToolStripMenuItem.Text = "Загрузка палат";
            загрузкаПалатToolStripMenuItem.Click += menuChart_Click;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 422);
            panel1.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            Name = "MainForm";
            Text = "Form1";
            Click += menuWards_Click;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuDirectories;
        private ToolStripMenuItem журналыToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem menuWards;
        private ToolStripMenuItem menuDiagnosis;
        private ToolStripMenuItem menuPeople;
        private ToolStripMenuItem отчетПоБольнымToolStripMenuItem;
        private ToolStripMenuItem загрузкаПалатToolStripMenuItem;
        private Panel panel1;
    }
}
