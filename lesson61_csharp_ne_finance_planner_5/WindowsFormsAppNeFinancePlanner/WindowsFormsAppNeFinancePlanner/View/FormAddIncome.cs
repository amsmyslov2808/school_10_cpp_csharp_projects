using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Presenter;

namespace WindowsFormsAppNeFinancePlanner.View
{
    // Окно ввода даты, категории, суммы и комментария к доходу.
    public partial class FormAddIncome : Form
    {
        private FormAddIncomePresenter _presenter;

        // Инициализируем элементы управления, созданные конструктором WinForms.
        public FormAddIncome()
        {
            InitializeComponent();
        }

        // Подключаем презентер и загружаем категории из общего справочника.
        private void FormAddIncome_Load(object sender, EventArgs e)
        {
            _presenter = new FormAddIncomePresenter(this, Model.Db.GetInstance());
            _presenter.FillComboBoxCategories();
        }

        // Вызываем добавление дохода. После возврата из метода окно сообщает OK и закрывается.
        private void buttonAddIncome_Click(object sender, EventArgs e)
        {
            _presenter.AddIncome();

            DialogResult = DialogResult.OK;

            Close();
        }

        // Закрываем окно без вызова добавления дохода.
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Если окно категорий возвращает OK, перечитываем справочник.
        private void buttonEditCategories_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormEditIncomeCategories() == DialogResult.OK)
            {
                _presenter.FillComboBoxCategories();

                DialogResult = DialogResult.OK;
            }
        }
    }
}
