using MosaicIS.Core.Models;
using System;
using System.Windows.Forms;

namespace MosaicIS.UI.Forms
{
    public partial class PartnerEditForm : Form
    {
        private Partner _partner;

        public PartnerEditForm(Partner partner)
        {
            _partner = partner;
            InitializeComponent();

            if (_partner != null)
            {
                // Режим редактирования
                this.Text = "Редактирование партнера";
                txtCompanyName.Text = _partner.CompanyName ?? "";
                txtLegalAddress.Text = _partner.LegalAddress ?? "";
                txtPhone.Text = _partner.Phone ?? "";
                txtEmail.Text = _partner.Email ?? "";
            }
            else
            {
                // Режим добавления
                this.Text = "Добавление партнера";
                _partner = new Partner();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            SavePartner();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void SavePartner()
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show("Введите название компании", "Ошибка");
                return;
            }

            // Сохраняем данные
            _partner.CompanyName = txtCompanyName.Text;
            _partner.LegalAddress = txtLegalAddress.Text;
            _partner.Phone = txtPhone.Text;
            _partner.Email = txtEmail.Text;

            // TODO: Вызвать сервис для сохранения
            MessageBox.Show("Функция сохранения будет реализована позже", "Информация");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}