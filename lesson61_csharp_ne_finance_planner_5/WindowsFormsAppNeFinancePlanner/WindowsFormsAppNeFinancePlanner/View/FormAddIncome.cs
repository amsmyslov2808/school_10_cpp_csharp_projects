using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Presenter;

namespace WindowsFormsAppNeFinancePlanner.View
{
    public partial class FormAddIncome : Form
    {
        // Отмечаем нажатие «Добавить доход» или получение OK из окна редактирования категорий.
        private bool hasChanges = false;
        private FormAddIncomePresenter _presenter;

        public FormAddIncome()
        {
            InitializeComponent();
        }

        private void FormAddIncome_Load(object sender, EventArgs e)
        {
            _presenter = new FormAddIncomePresenter(this, Db.GetInstance());
            _presenter.FillComboBoxCategories();
        }

        private void buttonAddIncome_Click(object sender, EventArgs e)
        {
            _presenter.AddIncome();

            hasChanges = true;

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonEditCategories_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormEditIncomeCategories() == DialogResult.OK)
            {
                _presenter.FillComboBoxCategories();

                hasChanges = true;
            }
        }

        // Сообщаем главному окну, что таблицу нужно обновить, даже при закрытии крестиком.
        private void FormAddIncome_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hasChanges == true)
            {
                DialogResult = DialogResult.OK;
            }
        }
    }
}
