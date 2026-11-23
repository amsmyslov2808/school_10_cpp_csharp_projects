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
    // View диалога: ввод данных и события кнопок; чтение и сохранение данных выполняет Presenter.
    public partial class FormAddIncome : Form
    {
        private FormAddIncomePresenter _presenter;

        public FormAddIncome()
        {
            // Элементы ввода и привязки событий определены в FormAddIncome.Designer.cs.
            InitializeComponent();
        }

        private void FormAddIncome_Load(object sender, EventArgs e)
        {
            // Используем ту же Model, что и главная форма, чтобы добавленный доход был виден в таблице.
            _presenter = new FormAddIncomePresenter(this, Model.Db.GetInstance());
            // Presenter получает категории из репозитория и показывает их в списке View.
            _presenter.FillComboBoxCategories();
        }

        private void buttonAddIncome_Click(object sender, EventArgs e)
        {
            // Цепочка сохранения: кнопка View -> Presenter -> Income -> репозиторий Model.
            _presenter.AddIncome();

            // Главная форма получает OK из ShowDialog() и обновляет таблицу.
            // Сейчас AddIncome() не возвращает признак успеха: OK устанавливается даже при пустой сумме.
            DialogResult = DialogResult.OK;

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // Закрытие без вызова Presenter.AddIncome(): новая запись не создается.
            Close();
        }
    }
}
