using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MosaicIS.UI.Forms.Main
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            SetupUIAccordingToRole();
            UpdateUserInfo();
            LoadDashboardData(); // Загружаем данные при старте
            InitializeSettingsTab();
        }

        private void SetupUIAccordingToRole()
        {
            var user = Session.CurrentUser;

            // Скрываем все вкладки сначала
            tabControlMain.TabPages.Clear();

            // Добавляем вкладки согласно роли
            string role = user.Role.ToLower();
            if (role == "admin")
            {
                tabControlMain.TabPages.AddRange(new TabPage[] {
                    tabDashboard, tabEmployees, tabUsers, tabReports, tabSettings });
            }
            else if (role == "manager")
            {
                tabControlMain.TabPages.AddRange(new TabPage[] {
                    tabDashboard, tabPartners, tabOrders, tabProducts, tabReports });
            }
            else if (role == "analyst")
            {
                tabControlMain.TabPages.AddRange(new TabPage[] {
                    tabDashboard, tabReports, tabAnalytics });
            }
            else if (role == "production_master")
            {
                tabControlMain.TabPages.AddRange(new TabPage[] {
                    tabDashboard, tabProduction, tabMaterials, tabQuality });
            }
            else
            {
                tabControlMain.TabPages.Add(tabDashboard);
            }
        }

        private void UpdateUserInfo()
        {
            if (MosaicIS.Session.CurrentUser?.Employee != null)
            {
                lblCurrentUser.Text = $"Пользователь: {MosaicIS.Session.CurrentUser.Employee.LastName} {MosaicIS.Session.CurrentUser.Employee.FirstName}";
                lblUserRole.Text = $"Роль: {GetRoleDisplayName(MosaicIS.Session.CurrentUser.Role)}";
                lblLoginTime.Text = $"Вход: {DateTime.Now:dd.MM.yyyy HH:mm}";
            }
        }

        private string GetRoleDisplayName(string role)
        {
            switch (role.ToLower())
            {
                case "admin":
                    return "Администратор";
                case "manager":
                    return "Менеджер";
                case "analyst":
                    return "Аналитик";
                case "production_master":
                    return "Мастер производства";
                case "employee":
                    return "Сотрудник";
                default:
                    return role;
            }
        }

        private void LoadPartnersData()
        {
            try
            {
                tabPartners.Controls.Clear();

                var partnersForm = new PartnersForm();
                partnersForm.TopLevel = false;
                partnersForm.FormBorderStyle = FormBorderStyle.None;
                partnersForm.Dock = DockStyle.Fill;
                tabPartners.Controls.Add(partnersForm);
                partnersForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка");
            }
        }


        private void LoadDashboardData()
        {
            try
            {
                var orderService = new MosaicIS.Core.BLL.Services.OrderService();
                var stats = orderService.GetOrderStatistics();

                lblTotalOrders.Text = stats.TotalOrders.ToString();
                lblPendingOrders.Text = stats.PendingOrders.ToString();
                lblCompletedOrders.Text = stats.CompletedOrders.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployeesData()
        {
            try
            {
                var employeeService = new MosaicIS.Core.BLL.Services.EmployeeService();
                var employees = employeeService.GetAllEmployees();

                // Создаем DataGridView для сотрудников если его нет
                if (dataGridViewEmployees == null)
                {
                    dataGridViewEmployees = new DataGridView();
                    dataGridViewEmployees.Dock = DockStyle.Fill;
                    dataGridViewEmployees.ReadOnly = true;
                    dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridViewEmployees.Location = new System.Drawing.Point(0, 0);
                    tabEmployees.Controls.Add(dataGridViewEmployees);
                }

                dataGridViewEmployees.DataSource = employees;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsersData()
        {
            try
            {
                var userService = new MosaicIS.Core.BLL.Services.UserService();
                var users = userService.GetAllUsers();

                // Создаем DataGridView для пользователей если его нет
                if (dataGridViewUsers == null)
                {
                    dataGridViewUsers = new DataGridView();
                    dataGridViewUsers.Dock = DockStyle.Fill;
                    dataGridViewUsers.ReadOnly = true;
                    dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridViewUsers.Location = new System.Drawing.Point(0, 0);
                    tabUsers.Controls.Add(dataGridViewUsers);
                }

                dataGridViewUsers.DataSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrdersData()
        {
            try
            {
                var orderService = new MosaicIS.Core.BLL.Services.OrderService();
                var orders = orderService.GetAllOrders();

                // Отладочная информация
                Console.WriteLine($"Загружено заказов: {orders?.Count ?? 0}");
                if (orders != null && orders.Count > 0)
                {
                    foreach (var order in orders)
                    {
                        Console.WriteLine($"Заказ: {order.OrderID}, Статус: {order.Status}, Сумма: {order.TotalAmount}");
                    }
                }

                // Создаем DataGridView для заказов если его нет
                if (dataGridViewOrders == null)
                {
                    dataGridViewOrders = new DataGridView();
                    dataGridViewOrders.Dock = DockStyle.Fill;
                    dataGridViewOrders.ReadOnly = true;
                    dataGridViewOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridViewOrders.Location = new Point(0, 40);

                    // Добавляем панель с кнопками управления
                    Panel pnlOrders = new Panel();
                    pnlOrders.Dock = DockStyle.Fill;

                    Panel pnlOrderButtons = new Panel();
                    pnlOrderButtons.Dock = DockStyle.Top;
                    pnlOrderButtons.Height = 40;
                    pnlOrderButtons.Padding = new Padding(5);

                    Button btnRefreshOrders = new Button();
                    btnRefreshOrders.Text = "Обновить";
                    btnRefreshOrders.Location = new Point(5, 5);
                    btnRefreshOrders.Size = new Size(80, 30);
                    btnRefreshOrders.Click += (s, e) => LoadOrdersData();

                    Button btnCreateOrder = new Button();
                    btnCreateOrder.Text = "Создать заявку";
                    btnCreateOrder.Location = new Point(95, 5);
                    btnCreateOrder.Size = new Size(100, 30);
                    btnCreateOrder.Click += (s, e) => CreateNewOrder();

                    pnlOrderButtons.Controls.Add(btnRefreshOrders);
                    pnlOrderButtons.Controls.Add(btnCreateOrder);

                    dataGridViewOrders.Dock = DockStyle.Fill;

                    pnlOrders.Controls.Add(dataGridViewOrders);
                    pnlOrders.Controls.Add(pnlOrderButtons);
                    tabOrders.Controls.Add(pnlOrders);
                }

                dataGridViewOrders.DataSource = orders;

                // Настраиваем отображение колонок для лучшего вида
                if (dataGridViewOrders.Columns.Count > 0)
                {
                    // Сначала сделаем все колонки видимыми
                    foreach (DataGridViewColumn column in dataGridViewOrders.Columns)
                    {
                        column.Visible = true;
                    }

                    // Настраиваем заголовки
                    if (dataGridViewOrders.Columns["OrderID"] != null)
                        dataGridViewOrders.Columns["OrderID"].HeaderText = "№";
                    if (dataGridViewOrders.Columns["OrderDate"] != null)
                        dataGridViewOrders.Columns["OrderDate"].HeaderText = "Дата создания";
                    if (dataGridViewOrders.Columns["Status"] != null)
                        dataGridViewOrders.Columns["Status"].HeaderText = "Статус";
                    if (dataGridViewOrders.Columns["TotalAmount"] != null)
                        dataGridViewOrders.Columns["TotalAmount"].HeaderText = "Сумма";
                    if (dataGridViewOrders.Columns["FinalAmount"] != null)
                        dataGridViewOrders.Columns["FinalAmount"].HeaderText = "Итоговая сумма";
                    if (dataGridViewOrders.Columns["DiscountPercent"] != null)
                        dataGridViewOrders.Columns["DiscountPercent"].HeaderText = "Скидка %";

                    // Форматируем даты и валюту
                    if (dataGridViewOrders.Columns["OrderDate"] != null)
                        dataGridViewOrders.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    if (dataGridViewOrders.Columns["TotalAmount"] != null)
                        dataGridViewOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
                    if (dataGridViewOrders.Columns["FinalAmount"] != null)
                        dataGridViewOrders.Columns["FinalAmount"].DefaultCellStyle.Format = "N2";
                    if (dataGridViewOrders.Columns["DiscountPercent"] != null)
                        dataGridViewOrders.Columns["DiscountPercent"].DefaultCellStyle.Format = "N1";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Ошибка LoadOrdersData: {ex.Message}");
            }
        }



        private void CreateNewOrder()
        {
            MessageBox.Show("Функция создания заявки будет реализована позже", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == tabDashboard)
            {
                LoadDashboardData();
            }
            else if (tabControlMain.SelectedTab == tabPartners)
            {
                LoadPartnersData();
            }
            else if (tabControlMain.SelectedTab == tabEmployees)
            {
                LoadEmployeesData();
            }
            else if (tabControlMain.SelectedTab == tabUsers)
            {
                LoadUsersData();
            }
            else if (tabControlMain.SelectedTab == tabOrders)
            {
                LoadOrdersData();
            }
            /*else if (tabControlMain.SelectedTab == tabProducts)
            {
                LoadProductsData();
            }*/
            else if (tabControlMain.SelectedTab == tabReports)
            {
                LoadReportsData();
            }
            else if (tabControlMain.SelectedTab == tabAnalytics)
            {
                LoadAnalyticsData();
            }
        }

        private void LoadReportsData()
        {
            // Заглушка для отчетов
            if (!tabReports.Controls.ContainsKey("lblReports"))
            {
                Label lblReports = new Label();
                lblReports.Name = "lblReports";
                lblReports.Text = "Система отчетов будет реализована в следующей версии";
                lblReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
                lblReports.Location = new System.Drawing.Point(50, 50);
                lblReports.AutoSize = true;
                tabReports.Controls.Add(lblReports);
            }
        }

        private void LoadAnalyticsData()
        {
            try
            {
                // Создаем панель для аналитики если ее нет
                if (!tabAnalytics.Controls.ContainsKey("pnlAnalytics"))
                {
                    Panel pnlAnalytics = new Panel();
                    pnlAnalytics.Name = "pnlAnalytics";
                    pnlAnalytics.Dock = DockStyle.Fill;
                    pnlAnalytics.Padding = new Padding(20);

                    // Заголовок
                    Label lblTitle = new Label();
                    lblTitle.Text = "Аналитика продаж и эффективности партнеров";
                    lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
                    lblTitle.Location = new Point(20, 20);
                    lblTitle.AutoSize = true;

                    // DataGridView для аналитики
                    DataGridView dgvAnalytics = new DataGridView();
                    dgvAnalytics.Name = "dataGridViewAnalytics";
                    dgvAnalytics.Location = new Point(20, 60);
                    dgvAnalytics.Size = new Size(800, 400);
                    dgvAnalytics.ReadOnly = true;
                    dgvAnalytics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    pnlAnalytics.Controls.Add(lblTitle);
                    pnlAnalytics.Controls.Add(dgvAnalytics);
                    tabAnalytics.Controls.Add(pnlAnalytics);
                }

                // Загружаем аналитические данные
                var analyticsService = new MosaicIS.Core.BLL.Services.AnalyticsService();
                var analyticsData = analyticsService.GetPartnerPerformanceAnalytics();

                var dataGridViewAnalytics = tabAnalytics.Controls["pnlAnalytics"].Controls["dataGridViewAnalytics"] as DataGridView;
                dataGridViewAnalytics.DataSource = analyticsData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки аналитики: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void btnAddPartner_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция добавления партнера будет реализована позже", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditPartner_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow != null)
            {
                MessageBox.Show("Функция редактирования партнера будет реализована позже", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите партнера для редактирования", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChangeRating_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow != null)
            {
                MessageBox.Show("Функция изменения рейтинга будет реализована позже", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите партнера для изменения рейтинга", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Подтверждение выхода",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция смены пароля будет реализована позже", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Информационная система 'Мозаика'\nВерсия 1.0\n© 2024", "О программе");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Подтверждение выхода",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void InitializeSettingsTab()
        {
            if (!tabSettings.Controls.ContainsKey("pnlSettings"))
            {
                Panel pnlSettings = new Panel();
                pnlSettings.Name = "pnlSettings";
                pnlSettings.Dock = DockStyle.Fill;
                pnlSettings.Padding = new Padding(20);

                Label lblSettings = new Label();
                lblSettings.Text = "Настройки системы";
                lblSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
                lblSettings.Location = new System.Drawing.Point(20, 20);
                lblSettings.AutoSize = true;

                Button btnBackup = new Button();
                btnBackup.Text = "Создать резервную копию БД";
                btnBackup.Location = new System.Drawing.Point(20, 60);
                btnBackup.Size = new System.Drawing.Size(200, 30);
                btnBackup.Click += (s, e) => MessageBox.Show("Функция резервного копирования будет реализована позже", "Информация");

                // Кнопка для пересоздания тестовых данных
                Button btnResetDB = new Button();
                btnResetDB.Text = "Пересоздать тестовые данные";
                btnResetDB.Location = new System.Drawing.Point(20, 100);
                btnResetDB.Size = new System.Drawing.Size(200, 30);
                btnResetDB.Click += (s, e) => ResetTestData();

                pnlSettings.Controls.Add(lblSettings);
                pnlSettings.Controls.Add(btnBackup);
                pnlSettings.Controls.Add(btnResetDB);
                tabSettings.Controls.Add(pnlSettings);
            }
        }

        private void ResetTestData()
        {
            try
            {
                var result = MessageBox.Show("Вы уверены, что хотите пересоздать тестовые данные? Все существующие данные будут удалены.",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Удаляем файл БД и создаем заново
                    string dbPath = "up.db";
                    if (File.Exists(dbPath))
                    {
                        File.Delete(dbPath);
                    }

                    MosaicIS.Core.DAL.DatabaseHelper.InitializeDatabase();
                    MessageBox.Show("Тестовые данные успешно созданы!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем данные на форме
                    LoadDashboardData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка пересоздания данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}