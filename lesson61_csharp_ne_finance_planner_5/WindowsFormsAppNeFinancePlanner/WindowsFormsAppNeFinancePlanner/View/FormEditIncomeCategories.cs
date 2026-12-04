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
using WindowsFormsAppNeFinancePlanner.Model;

namespace WindowsFormsAppNeFinancePlanner.View
{
    // Окно со списком категорий доходов и кнопками управления справочником.
    public partial class FormEditIncomeCategories : Form
    {
        // Разрешение на закрытие выставляет кнопка закрытия окна.
        private bool canClose = false;
        private FormEditIncomeCategoriesPresenter _presenter;

        // Инициализируем список и кнопки, настроенные в конструкторе формы.
        public FormEditIncomeCategories()
        {
            InitializeComponent();
        }

        // Пока обработчик только выставляет результат OK. Переименование ещё не реализовано.
        private void buttonRenameCategory_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        // Пока обработчик только выставляет результат OK. Удаление ещё не реализовано.
        private void buttonDeleteCategory_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        // Пока обработчик только выставляет результат OK. Добавление ещё не реализовано.
        private void buttonAddCategory_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        // Отменяем попытку закрытия, пока флаг canClose сброшен.
        private void FormEditIncomeCategories_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (canClose == false)
            {
                e.Cancel = true;
            }
        }

        // Выставляем флаг, чтобы обработчик FormClosing разрешил закрыть окно.
        private void buttonCloseForm_Click(object sender, EventArgs e)
        {
            canClose = true;
            Close();
        }

        // Подключаем презентер и заполняем список при открытии окна.
        private void FormEditIncomeCategories_Load(object sender, EventArgs e)
        {
            _presenter = new FormEditIncomeCategoriesPresenter(this, Db.GetInstance());
            _presenter.FillListBoxCategories();
        }
    }
}
