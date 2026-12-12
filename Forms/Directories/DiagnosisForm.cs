using HospitalClient.Models;
using HospitalClient.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HospitalClient.Forms.Directories
{
    public partial class DiagnosisForm : Form
    {
        private readonly IRepositories<Diagnosis> _repo = new DiagnosisRepository();

        public DiagnosisForm()
        {
            InitializeComponent();
            Load += DiagnosisForm_Load;
        }

        private void DiagnosisForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }


        private void LoadData()
        {
            try
            {
                dvgDiagnosis.DataSource = _repo.GetAll();
                dvgDiagnosis.Columns["id"].Visible = false;
                dvgDiagnosis.Columns["name"].HeaderText = "Название диагноза";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var f = new DiagnosisEditForm();
            if (f.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dvgDiagnosis.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите диагноз для редактирования.");
                return;
            }

            var diagnosis = new Diagnosis
            {
                Id = Convert.ToInt32(dvgDiagnosis.CurrentRow.Cells["id"].Value),
                Name = Convert.ToString(dvgDiagnosis.CurrentRow.Cells["name"].Value) ?? ""
            };

            using var f = new DiagnosisEditForm(diagnosis);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dvgDiagnosis.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите диагноз для удаления.");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранный диагноз?", "Подтверждение удаления", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dvgDiagnosis.CurrentRow.Cells["id"].Value);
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
