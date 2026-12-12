using HospitalClient.Forms.Directories;
using HospitalClient.Forms.Magazine;
using HospitalClient.Forms.Reports;
using HospitalClient.Models;

namespace HospitalClient
{
    public partial class MainForm : Form
    {
        private readonly User _user;

        public MainForm(User user)
        {
            InitializeComponent();
            _user = user;
            Text = $"Приёмное отделение — {user.Login} ({user.Role})";
            ApplyRights();
        }

        // Универсальное открытие формы внутри панели главного окна
        private void OpenForm<T>() where T : Form, new()
        {
            // закрываем предыдущую форму
            foreach (Control c in panel1.Controls.OfType<Form>().ToArray())
                ((Form)c).Close();

            var form = new T
            {
                TopLevel = false,                    // форма становится обычным контролом
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill                // растягивается на всю панель
            };

            panel1.Controls.Add(form);
            form.Show();
        }

        // Права по ролям
        private void ApplyRights()
        {
            bool isAdmin = _user.Role == "admin";
            menuDiagnosis.Enabled = isAdmin;
        }

        // Пункты меню

        private void menuWards_Click(object sender, EventArgs e)
        {

        }
        private void menuWards_Click_1(object sender, EventArgs e)
            => OpenForm<WardsForm>();

        private void menuDiagnosis_Click(object sender, EventArgs e)
            => OpenForm<DiagnosisForm>();

        private void menuPeople_Click(object sender, EventArgs e)
            => OpenForm<PeopleForm>();

        private void menuPatientsReport_Click(object sender, EventArgs e)
            => OpenForm<PatientsReportForm>();

        private void menuChart_Click(object sender, EventArgs e)
            => OpenForm<WardLoadChartForm>();
    }
}