using MosaicIS.Core.BLL.Services;
using MosaicIS.Core.Models;
using System;
using System.Windows.Forms;

namespace MosaicIS.UI.Forms
{
    public partial class PartnersForm : BaseDataForm
    {
        private PartnerService _partnerService;

        public PartnersForm()
        {
            InitializeComponent(); // Важно: сначала инициализируем компоненты базового класса
            _partnerService = new PartnerService();
            InitializeCustomComponents();
            RefreshData();
            ConfigureDataGridViewColumns();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Управление партнерами";

            // Добавляем кнопки
            AddButton("Обновить", (s, e) => RefreshData());
            AddButton("Добавить", (s, e) => AddRecord(), 90);
            AddButton("Изменить", (s, e) => EditRecord(), 175);
            AddButton("Удалить", (s, e) => DeleteRecord(), 260);
        }

        protected override void RefreshData()
        {
            try
            {
                var partners = _partnerService.GetAllPartners();

                // Проверяем, что dataGridView существует
                if (dataGridView == null)
                {
                    MessageBox.Show("DataGridView не инициализирован", "Ошибка");
                    return;
                }

                dataGridView.DataSource = partners;

                // Отладочная информация
                Console.WriteLine($"Загружено партнеров: {partners.Count}");
                if (dataGridView.Columns.Count > 0)
                {
                    Console.WriteLine("Колонки в DataGridView:");
                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        Console.WriteLine($" - {column.Name} ({column.HeaderText})");
                    }
                }

                // Настраиваем колонки
                ConfigureDataGridViewColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка");
                Console.WriteLine($"Ошибка RefreshData: {ex.Message}");
            }
        }

        protected override void AddRecord()
        {
            try
            {
                var editForm = new PartnerEditForm(null);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка");
            }
        }

        protected override void EditRecord()
        {
            if (!IsRowSelected()) return;

            var partner = GetSelectedRecord<Partner>();
            if (partner != null)
            {
                try
                {
                    var editForm = new PartnerEditForm(partner);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        RefreshData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при редактировании: {ex.Message}", "Ошибка");
                }
            }
        }

        protected override void DeleteRecord()
        {
            if (!IsRowSelected()) return;

            var partner = GetSelectedRecord<Partner>();
            if (partner != null)
            {
                var result = MessageBox.Show(
                    $"Удалить партнера '{partner.CompanyName}'?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    MessageBox.Show("Функция удаления будет реализована позже", "Информация");
                    RefreshData();
                }
            }
        }
        private void ConfigureDataGridViewColumns()
        {
            // Временно закомментируем настройку колонок
            /*
            if (dataGridView == null || dataGridView.Columns.Count == 0)
                return;

            if (dataGridView.Columns["PartnerID"] != null)
            {
                dataGridView.Columns["PartnerID"].HeaderText = "ID";
                dataGridView.Columns["PartnerID"].Width = 50;
            }
            */
        }

        // Вспомогательный метод для безопасной установки заголовков
        private void SetColumnHeader(string columnName, string headerText)
        {
            if (dataGridView.Columns[columnName] != null)
                dataGridView.Columns[columnName].HeaderText = headerText;
        }
    }
}