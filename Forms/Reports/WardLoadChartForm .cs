using HospitalClient.Repositories;
using HospitalClient.Services;
using System.Data;

namespace HospitalClient.Forms.Reports
{
    public partial class WardLoadChartForm : Form
    {
        private readonly RaportRepository _repo = new();
        private DataTable _data = new();

        public WardLoadChartForm()
        {
            InitializeComponent();
            Load += WardLoadChartForm_Load;
        }

        private void WardLoadChartForm_Load(object sender, EventArgs e)
        {
            try
            {
                _data = _repo.GetWardLoad();
                dgvLoad.DataSource = _data;
                dgvLoad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvLoad.ReadOnly = true;
                dgvLoad.AllowUserToAddRows = false;
                if (_data.Rows.Count == 0)
                    MessageBox.Show("Функция get_ward_load() не вернула данные для отчёта.", "Отчёт");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ReportService.Export(_data, "Загрузка палат");
        }
    }
}