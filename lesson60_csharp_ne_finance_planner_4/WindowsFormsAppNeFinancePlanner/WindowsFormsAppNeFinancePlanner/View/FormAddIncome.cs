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
    // Диалог для ввода одного дохода.
    public partial class FormAddIncome : Form
    {
        // Презентер заполняет список категорий и передаёт введённый доход в модель.
        private FormAddIncomePresenter _presenter;

        public FormAddIncome()
        {
            // Создаёт поля ввода и подключает обработчики кнопок.
            InitializeComponent();
        }

        // При открытии диалога подключаем общее хранилище и загружаем категории в список.
        private void FormAddIncome_Load(object sender, EventArgs e)
        {
            _presenter = new FormAddIncomePresenter(this, Model.Db.GetInstance());
            _presenter.FillComboBoxCategories();
        }

        // Передаём поля презентеру. Когда его вызов возвращается, диалог закрывается с результатом OK.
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
    }
}
