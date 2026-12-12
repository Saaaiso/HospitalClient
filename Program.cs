using HospitalClient.Forms;
using HospitalClient.Models;
using HospitalClient.Services;
using System;
using System.Collections.Generic;

namespace HospitalClient
{
    public static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            try
            {
                AuthService.CreateUserIfMissing("admin", "admin123", "admin");
                AuthService.CreateUserIfMissing("user", "user123", "user");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось подготовить пользователей для входа: {ex.Message}",
                    "Ошибка запуска",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK)
                return;
            if (login.CurrentUser is not User currentUser)
                return;

            Application.Run(new MainForm(currentUser));
        }
    }
}