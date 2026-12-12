using HospitalClient.Forms.Directories;
using HospitalClient.Models;
using HospitalClient.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HospitalClient.Forms.Magazine
{
    public partial class PeopleForm : Form
    {
        private readonly IRepositories<People> _repo = new PeopleRepository();

        public PeopleForm()
        {
            InitializeComponent();
            Load += PeopleForm_Load;
        }

        private void PeopleForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }


        private void LoadData()
        {
            try
            {
                dgvPeople.DataSource = _repo.GetAll();
                dgvPeople.Columns["id"].Visible = false;
                dgvPeople.Columns["first_name"].HeaderText = "Имя";
                dgvPeople.Columns["last_name"].HeaderText = "Фамилия";
                dgvPeople.Columns["father_name"].HeaderText = "Отчество";
                dgvPeople.Columns["ward_id"].Visible = false;
                dgvPeople.Columns["diagnosis_id"].Visible = false;
                dgvPeople.Columns["ward_name"].HeaderText = "Палата";
                dgvPeople.Columns["diagnosis_name"].HeaderText = "Диагноз";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var f = new PeopleEditForm();
            if (f.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите пациента для редактирования.");
                return;
            }

            var people = new People
            {
                Id = Convert.ToInt32(dgvPeople.CurrentRow.Cells["id"].Value),
                FirstName = Convert.ToString(dgvPeople.CurrentRow.Cells["first_name"].Value) ?? "",
                LastName = Convert.ToString(dgvPeople.CurrentRow.Cells["last_name"].Value) ?? "",
                FatherName = Convert.ToString(dgvPeople.CurrentRow.Cells["father_name"].Value) ?? "",
                WardId = Convert.ToInt32(dgvPeople.CurrentRow.Cells["ward_id"].Value),
                WardName = Convert.ToString(dgvPeople.CurrentRow.Cells["ward_name"].Value) ?? "",
                DiagnosisId = Convert.ToInt32(dgvPeople.CurrentRow.Cells["diagnosis_id"].Value),
                DiagnosisName = Convert.ToString(dgvPeople.CurrentRow.Cells["diagnosis_name"].Value) ?? ""
            };

            using var f = new PeopleEditForm(people);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPeople.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите пациента для удаления.");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранный пациент?", "Подтверждение удаления", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvPeople.CurrentRow.Cells["id"].Value);
                try
                {
                    _repo.Delete(id);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении данных: {ex.Message}");
                }
            }
        }
    }
}
