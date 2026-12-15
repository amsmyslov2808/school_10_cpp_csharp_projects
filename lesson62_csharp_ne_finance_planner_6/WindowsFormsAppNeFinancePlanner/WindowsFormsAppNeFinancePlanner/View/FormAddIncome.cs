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
        // Флаг запрашивает обновление таблицы после попытки добавить доход или после OK из редактора категорий.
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
        }

        // Закрываем окно. Обработчик FormClosing передаст результат главной форме.
        private void buttonClose_Click(object sender, EventArgs e)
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

        // Передаём запрос на обновление главному окну при любом способе закрытия формы.
        private void FormAddIncome_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hasChanges == true)
            {
                DialogResult = DialogResult.OK;
            }
        }
    }
}
