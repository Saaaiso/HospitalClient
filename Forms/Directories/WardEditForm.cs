using HospitalClient.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HospitalClient.Models;
using Npgsql;

namespace HospitalClient.Forms
{
    public partial class WardEditForm : Form
    {
        private readonly IRepositories<Ward> _repo = new WardRepository();
        private readonly Ward _ward;
        public WardEditForm(Ward? ward = null)
        {
            InitializeComponent();

            _ward = ward ?? new Ward();
            Text = _ward.Id == 0 ? "Новая палата" : "Редактирование палаты";

            txtName.Text = _ward.Name;
            numMax.Value = _ward.MaxCount > 0 ? _ward.MaxCount : 1;
        }

        private void WardEditForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название палаты", "Внимание");
                txtName.Focus();
                return;
            }

            _ward.Name = txtName.Text.Trim();
            _ward.MaxCount = (int)numMax.Value;

            try
            {
                if (_ward.Id == 0)
                    _repo.Add(_ward);
                else
                    _repo.Update(_ward);

                DialogResult = DialogResult.OK;   // окно закроется само
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText, "Ошибка");
            }
        }
    }
}
