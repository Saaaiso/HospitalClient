using HospitalClient.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HospitalClient.Models;

namespace HospitalClient.Forms
{
    public partial class LoginForm : Form
    {
        public User? CurrentUser { get; private set; }
        public LoginForm()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || txtPassword.Text == "")
            {
                MessageBox.Show("Введите логин и пароль", "Внимание");
                return;
            }

            try
            {
                CurrentUser = AuthService.Login(txtLogin.Text, txtPassword.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка подключения");
                return;
            }

            if (CurrentUser == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка входа");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            DialogResult = DialogResult.OK;   // окно закроется, дальше откроется MainForm
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
