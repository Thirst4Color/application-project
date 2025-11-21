using System;
using System.Windows.Forms;

namespace MosaicIS.UI.Forms
{
    public partial class BaseDataForm : Form
    {
        protected DataGridView dataGridView;
        protected Panel panelButtons;

        public BaseDataForm()
        {
            InitializeComponent();
        }

        protected void AddButton(string text, EventHandler clickHandler, int x = 5)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new System.Drawing.Point(x, 5);
            button.Size = new System.Drawing.Size(80, 30);
            button.Click += clickHandler;
            panelButtons.Controls.Add(button);
        }

        protected virtual void RefreshData()
        {
            MessageBox.Show("Метод RefreshData должен быть переопределен", "Информация");
        }

        protected virtual void AddRecord()
        {
            MessageBox.Show("Метод AddRecord должен быть переопределен", "Информация");
        }

        protected virtual void EditRecord()
        {
            MessageBox.Show("Метод EditRecord должен быть переопределен", "Информация");
        }

        protected virtual void DeleteRecord()
        {
            MessageBox.Show("Метод DeleteRecord должен быть переопределен", "Информация");
        }

        protected bool IsRowSelected()
        {
            if (dataGridView == null || dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись", "Информация");
                return false;
            }
            return true;
        }

        protected T GetSelectedRecord<T>() where T : class
        {
            return dataGridView?.CurrentRow?.DataBoundItem as T;
        }
    }
}