using HospitalClient.Models;
using HospitalClient.Repositories;
using System;
using System.Windows.Forms;

namespace HospitalClient.Forms.Magazine
{
    public partial class PeopleEditForm : Form
    {
        private readonly IRepositories<People> _repo = new PeopleRepository();
        private readonly WardRepository _wardRepository = new();
        private readonly DiagnosisRepository _diagnosisRepository = new();
        private readonly People _people;

        public PeopleEditForm(People? people = null)
        {
            InitializeComponent();

            _people = people ?? new People();
            Text = _people.Id == 0 ? "Новый пациент" : "Редактирование пациента";
            txtFirstName.Text = _people.FirstName;
            txtLastName.Text = _people.LastName;
            txtFatherName.Text = _people.FatherName;
            LoadLookups();
        }

        private void LoadLookups()
        {
            try
            {
                cmbWards.DisplayMember = "name";
                cmbWards.ValueMember = "id";
                cmbWards.DataSource = _wardRepository.GetAvailableWards(_people.Id);
                if (_people.WardId != 0)
                    cmbWards.SelectedValue = _people.WardId;

                cmbDiagnosis.DisplayMember = "name";
                cmbDiagnosis.ValueMember = "id";
                cmbDiagnosis.DataSource = _diagnosisRepository.GetAll();
                if (_people.DiagnosisId != 0)
                    cmbDiagnosis.SelectedValue = _people.DiagnosisId;

                if (cmbWards.Items.Count == 0)
                {
                    MessageBox.Show("Нет палат со свободными местами.", "Внимание");
                    btnSave.Enabled = false;
                }
                else if (cmbDiagnosis.Items.Count == 0)
                {
                    MessageBox.Show("Сначала добавьте хотя бы один диагноз.", "Внимание");
                    btnSave.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке палат и диагнозов: {ex.Message}", "Ошибка");
                btnSave.Enabled = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите имя и фамилию пациента.", "Внимание");
                return;
            }

            if (cmbWards.SelectedValue == null || cmbDiagnosis.SelectedValue == null)
            {
                MessageBox.Show("Выберите палату и диагноз.", "Внимание");
                return;
            }

            _people.FirstName = txtFirstName.Text.Trim();
            _people.LastName = txtLastName.Text.Trim();
            _people.FatherName = txtFatherName.Text.Trim();
            _people.WardId = Convert.ToInt32(cmbWards.SelectedValue);
            _people.DiagnosisId = Convert.ToInt32(cmbDiagnosis.SelectedValue);

            try
            {
                if (_people.Id == 0)
                    _repo.Add(_people);
                else
                    _repo.Update(_people);

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении пациента: {ex.Message}", "Ошибка");
            }
        }
    }
}
