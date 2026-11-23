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
    // Посредник диалога: переносит категории из Model во View, а введенный доход — из View в Model.
    internal class FormAddIncomePresenter
    {
        // Ссылки на конкретную View и общее хранилище Model передаются через конструктор.
        private FormAddIncome _formAddIncome;
        private Db _db;

        public FormAddIncomePresenter(FormAddIncome formAddIncome, Db db)
        {
            _formAddIncome = formAddIncome;
            _db = db;
        }

        public void FillComboBoxCategories()
        {
            // Повторное заполнение не должно добавлять те же категории еще раз.
            _formAddIncome.comboBoxCategory.Items.Clear();

            // В Items сохраняются сами сущности: при добавлении дохода получим выбранный объект.
            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formAddIncome.comboBoxCategory.Items.Add(category);
            }

            // Пользователь видит Name, хотя SelectedItem остается объектом IncomeCategory.
            _formAddIncome.comboBoxCategory.DisplayMember = "Name";
            // Предполагаем, что категории уже созданы в Db.FillMockData() и список не пуст.
            _formAddIncome.comboBoxCategory.SelectedIndex = 0;

        }

        public void AddIncome()
        {
            //todo : добавить проверку на пустые значения
            // Пока проверяется только пустая сумма; формат числа и остальные поля здесь не проверяются.

            if (_formAddIncome.textBoxMoney.Text == "")
            {
                MessageBox.Show("Введите сумму дохода");
                return;
            }


            // Считываем значения View и переводим их в данные сущности Model.
            DateTime occurredAt = _formAddIncome.dateTimePickerOccurredAt.Value;

            IncomeCategory category = (IncomeCategory)_formAddIncome.comboBoxCategory.SelectedItem;

            string comment = _formAddIncome.richTextBoxComment.Text;

            // Parse требует целое число в допустимом диапазоне int; иной ввод вызовет исключение.
            int money = int.Parse(_formAddIncome.textBoxMoney.Text);

            // Репозиторий назначит Id и сохранит Income в памяти общего Db.
            // Главная таблица обновится позже: диалог вернет OK, и FormMain вызовет свой Presenter.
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
