using HospitalClient.Repositories;
using HospitalClient.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HospitalClient.Forms.Reports
{
    public partial class PatientsReportForm : Form
    {
        private readonly RaportRepository _repo = new();
        private DataTable _data = new();

        public PatientsReportForm()
        {
            InitializeComponent();
            Load += PatientsReportForm_Load;
        }

        private void PatientsReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                _data = _repo.GetPatients();
                dgvReport.DataSource = _data;
                dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (_data.Rows.Count == 0)
                    MessageBox.Show("В базе пока нет пациентов для отчёта.", "Отчёт");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ReportService.Export(_data, "Отчет по больным");
        }
    }
}
