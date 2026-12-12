using HospitalClient.Models;
using HospitalClient.Repositories;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HospitalClient.Forms.Directories
{
    public partial class DiagnosisEditForm : Form
    {
        private readonly IRepositories<Diagnosis> _repo = new DiagnosisRepository();
        private readonly Diagnosis _diagnosis;
        public DiagnosisEditForm(Diagnosis? diag = null)
        {
            InitializeComponent();

            _diagnosis = diag ?? new Diagnosis();
            Text = _diagnosis.Id == 0 ? "Новый диагноз" : "Редактирование диагноза";

            textBox1.Text = _diagnosis.Name;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace( textBox1.Text))
            {
                MessageBox.Show("Введите название диагноза", "Внимание");
                textBox1.Focus();
                return;
            }

            _diagnosis.Name = textBox1.Text.Trim();

            try
            {
                if (_diagnosis.Id == 0)
                    _repo.Add(_diagnosis);
                else
                    _repo.Update(_diagnosis);

                DialogResult = DialogResult.OK;   // окно закроется само
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText, "Ошибка");
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
