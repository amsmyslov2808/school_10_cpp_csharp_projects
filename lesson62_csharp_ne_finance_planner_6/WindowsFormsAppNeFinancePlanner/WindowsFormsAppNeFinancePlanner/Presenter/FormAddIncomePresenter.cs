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
    internal class FormAddIncomePresenter
    {
        private FormAddIncome _formAddIncome;
        private Db _db;

        public FormAddIncomePresenter(FormAddIncome formAddIncome, Db db)
        {
            _formAddIncome = formAddIncome;
            _db = db;
        }

        public void FillComboBoxCategories()
        {
            _formAddIncome.comboBoxCategory.Items.Clear();

            List<IncomeCategory> categories = _db.GetRepositoryIncomesCategories().GetAllCategories();

            foreach (IncomeCategory category in categories)
            {
                _formAddIncome.comboBoxCategory.Items.Add(category);
            }

            // Пользователь видит названия, а SelectedItem возвращает сам объект категории.
            _formAddIncome.comboBoxCategory.DisplayMember = "Name";
            _formAddIncome.comboBoxCategory.SelectedIndex = 0;

        }

        public void AddIncome()
        {
            // При ошибке возвращаемся из метода до добавления записи в репозиторий.
            DateTime occurredAt = _formAddIncome.dateTimePickerOccurredAt.Value;

            if (occurredAt > DateTime.Now)
            {
                MessageBox.Show($"Введите корректную дату дохода. Дата дохода не может быть больше текущей даты и времени {DateTime.Now}");
                return;
            }

            IncomeCategory category = (IncomeCategory)_formAddIncome.comboBoxCategory.SelectedItem;

            int money = 0;
            if (PresenterUtils.InputInt(_formAddIncome.textBoxMoney.Text, 0, int.MaxValue, out money) == false)
            {
                MessageBox.Show($"Введите корректную сумму дохода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            // Минимальная длина 0 разрешает оставить комментарий пустым.
            string comment = string.Empty;

            if (PresenterUtils.InputString(_formAddIncome.richTextBoxComment.Text, 0, 100, out comment) == false)
            {
                MessageBox.Show($"Введите корректный комментарий. Длина комментария должна быть от 0 до 100 символов");
                return;
            }

            _db.GetRepositoryIncomes().AddIncome(new Income
            {
                OccurredAt = occurredAt,
                Category = category,
                Comment = comment,
                Money = money
            });

            MessageBox.Show("Доход успешно добавлен");

            // После добавления очищаем поля для следующего дохода в том же окне.
            _formAddIncome.textBoxMoney.Clear();
            _formAddIncome.richTextBoxComment.Clear();

            _formAddIncome.dateTimePickerOccurredAt.Value = DateTime.Now;
            _formAddIncome.comboBoxCategory.SelectedIndex = 0;
        }

        public DialogResult ShowDialogFormEditIncomeCategories()
        {
            FormEditIncomeCategories formEditIncomeCategories = new FormEditIncomeCategories();

            return formEditIncomeCategories.ShowDialog();
        }
    }
}
