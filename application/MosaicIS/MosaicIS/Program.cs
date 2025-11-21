using MosaicIS.Core.DAL;
using MosaicIS.UI.Forms.Auth;
using MosaicIS.UI.Forms.Main;
using System;
using System.Windows.Forms;

namespace MosaicIS.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Инициализация базы данных
            DatabaseHelper.InitializeDatabase();

            // Показываем форму авторизации
            var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm());
            }
        }
    }
}