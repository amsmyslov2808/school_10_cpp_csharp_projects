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
    // Связывает поля диалога с репозиториями доходов и категорий.
    internal class FormAddIncomePresenter
    {
        // Диалог, из которого презентер читает поля ввода.
        private FormAddIncome _formAddIncome;
        // Общее хранилище категорий и добавляемых доходов.
        private Db _db;

        // Получает диалог и хранилище, с которыми будет работать.
        public FormAddIncomePresenter(FormAddIncome formAddIncome, Db db)
        {
            _formAddIncome = formAddIncome;
            _db = db;
        }

        // Заменяет содержимое выпадающего списка актуальными категориями.
        public void FillComboBoxCategories()
        {
            _formAddIncome.comboBoxCategory.Items.Clear();

            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formAddIncome.comboBoxCategory.Items.Add(category);
            }

            // Показываем название каждой категории и выбираем первый пункт.
            _formAddIncome.comboBoxCategory.DisplayMember = "Name";
            _formAddIncome.comboBoxCategory.SelectedIndex = 0;

        }

        // Читает поля диалога и добавляет доход в репозиторий.
        public void AddIncome()
        {
            //todo : добавить проверку на пустые значения

            // Для пустой суммы показываем сообщение и выходим без добавления записи.
            if (_formAddIncome.textBoxMoney.Text == "")
            {
                MessageBox.Show("Введите сумму дохода");
                return;
            }


            // Читаем выбранную дату, объект категории и текст комментария.
            DateTime occurredAt = _formAddIncome.dateTimePickerOccurredAt.Value;

            IncomeCategory category = (IncomeCategory)_formAddIncome.comboBoxCategory.SelectedItem;

            string comment = _formAddIncome.richTextBoxComment.Text;

            // Преобразуем текст суммы в целое число.
            int money = int.Parse(_formAddIncome.textBoxMoney.Text);

            // Передаём доход в репозиторий, где ему присвоят идентификатор.
            _db.GetRepositoryIncomes().AddIncome(new Income
            {
                OccurredAt = occurredAt,
                Category = category,
                Comment = comment,
                Money = money
            });
        }
    }
}
