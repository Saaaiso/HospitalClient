using HospitalClient.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using HospitalClient.Models;
using HospitalClient.Forms;

namespace HospitalClient.Forms.Directories
{
    public partial class WardsForm : Form
    {
        private readonly IRepositories<Ward> _repo = new WardRepository();

        public WardsForm()
        {
            InitializeComponent();
            Load += WardsForm_Load;
        }

        private void WardsForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }


        private void LoadData()
        {
            try
            {
                dgvWards.DataSource = _repo.GetAll();
                dgvWards.Columns["id"].Visible = false;
                dgvWards.Columns["name"].HeaderText = "Название палаты";
                dgvWards.Columns["max_count"].HeaderText = "Максимальное количество пациентов";
                dgvWards.Columns["occupied_count"].HeaderText = "Сейчас лежит";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var f = new WardEditForm();
            if (f.ShowDialog() == DialogResult.OK)
                LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvWards.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите палату для редактирования.");
                return;
            }

            var ward = new Ward
            {
                Id = Convert.ToInt32(dgvWards.CurrentRow.Cells["id"].Value),
                Name = Convert.ToString(dgvWards.CurrentRow.Cells["name"].Value) ?? "",
                MaxCount = Convert.ToInt32(dgvWards.CurrentRow.Cells["max_count"].Value)
            };

            using var f = new WardEditForm(ward);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWards.CurrentRow == null)
            {
                MessageBox.Show("Пожалуйста, выберите отделение для удаления.");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранное отделение?", "Подтверждение удаления", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvWards.CurrentRow.Cells["id"].Value);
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
