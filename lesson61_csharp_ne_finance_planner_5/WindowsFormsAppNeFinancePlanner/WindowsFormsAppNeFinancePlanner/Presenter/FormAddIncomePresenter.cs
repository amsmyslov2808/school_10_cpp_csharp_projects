using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.View;

namespace WindowsFormsAppNeFinancePlanner.Presenter
{
    // Загружает категории для формы и передаёт новый доход в репозиторий.
    internal class FormAddIncomePresenter
    {
        private FormAddIncome _formAddIncome;
        private Db _db;

        // Сохраняем ссылки на форму и общее хранилище.
        public FormAddIncomePresenter(FormAddIncome formAddIncome, Db db)
        {
            _formAddIncome = formAddIncome;
            _db = db;
        }

        // Заполняем список объектами категорий, показываем их названия и выбираем первый пункт.
        public void FillComboBoxCategories()
        {
            _formAddIncome.comboBoxCategory.Items.Clear();

            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formAddIncome.comboBoxCategory.Items.Add(category);
            }

            _formAddIncome.comboBoxCategory.DisplayMember = "Name";
            _formAddIncome.comboBoxCategory.SelectedIndex = 0;

        }

        // Считываем поля формы и добавляем запись в память.
        public void AddIncome()
        {
            //todo : добавить проверку на пустые значения

            // При пустой сумме показываем сообщение и выходим до добавления записи.
            if (_formAddIncome.textBoxMoney.Text == "")
            {
                MessageBox.Show("Введите сумму дохода");
                return;
            }


            DateTime occurredAt = _formAddIncome.dateTimePickerOccurredAt.Value;

            IncomeCategory category = (IncomeCategory)_formAddIncome.comboBoxCategory.SelectedItem;

            string comment = _formAddIncome.richTextBoxComment.Text;

            // Преобразуем введённую сумму в целое число.
            int money = int.Parse(_formAddIncome.textBoxMoney.Text);

            // Репозиторий присвоит записи идентификатор. Запись на диск выполняется при закрытии главного окна.
            _db.GetRepositoryIncomes().AddIncome(new Income
            {
                OccurredAt = occurredAt,
                Category = category,
                Comment = comment,
                Money = money
            });
        }

        // Открываем окно категорий и возвращаем результат, по которому форма решает, нужно ли обновить список.
        public DialogResult ShowDialogFormEditIncomeCategories()
        {
            FormEditIncomeCategories formEditIncomeCategories = new FormEditIncomeCategories();

            FormEditIncomeCategoriesPresenter formEditIncomeCategoriesPresenter = new FormEditIncomeCategoriesPresenter(formEditIncomeCategories, _db);


            return formEditIncomeCategories.ShowDialog();
        }
    }
}
