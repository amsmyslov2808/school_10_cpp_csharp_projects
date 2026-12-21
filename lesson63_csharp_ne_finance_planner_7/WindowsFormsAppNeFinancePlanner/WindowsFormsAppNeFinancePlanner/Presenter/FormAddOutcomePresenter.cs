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
    internal class FormAddOutcomePresenter
    {
        private FormAddOutcome _formAddOutcome;
        private Db _db;

        public FormAddOutcomePresenter(FormAddOutcome formAddOutcome, Db db)
        {
            _formAddOutcome = formAddOutcome;
            _db = db;
        }

        public void FillComboBoxCategories()
        {
            _formAddOutcome.comboBoxCategory.Items.Clear();

            List<OutcomeCategory> categories = _db.GetRepositoryOutcomesCategories().GetAllCategories();

            foreach (OutcomeCategory category in categories)
            {
                _formAddOutcome.comboBoxCategory.Items.Add(category);
            }

            _formAddOutcome.comboBoxCategory.DisplayMember = "Name";
            if (_formAddOutcome.comboBoxCategory.Items.Count > 0)
            {
                _formAddOutcome.comboBoxCategory.SelectedIndex = 0;
            }

        }

        // Проверяем дату, сумму и длину комментария перед добавлением записи.
        public void AddOutcome()
        {
            DateTime occurredAt = _formAddOutcome.dateTimePickerOccurredAt.Value;

            if (occurredAt > DateTime.Now)
            {
                MessageBox.Show($"Введите корректную дату расхода. Дата расхода не может быть больше текущей даты и времени {DateTime.Now}");
                return;
            }

            OutcomeCategory category = (OutcomeCategory)_formAddOutcome.comboBoxCategory.SelectedItem;
            if (category == null)
            {
                MessageBox.Show("Выберите категорию расхода");
                return;
            }

            int money = 0;
            if (PresenterUtils.InputInt(_formAddOutcome.textBoxMoney.Text, 0, int.MaxValue, out money) == false)
            {
                MessageBox.Show($"Введите корректную сумму расхода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            string comment = string.Empty;

            if (PresenterUtils.InputString(_formAddOutcome.richTextBoxComment.Text, 0, 100, out comment) == false)
            {
                MessageBox.Show($"Введите корректный комментарий. Длина комментария должна быть от 0 до 100 символов");
                return;
            }

            // Репозиторий присваивает записи новый ID. Запись попадёт в файл при сохранении данных.
            _db.GetRepositoryOutcomes().AddOutcome(new Outcome
            {
                OccurredAt = occurredAt,
                Category = category,
                Comment = comment,
                Money = money
            });

            MessageBox.Show("Расход успешно добавлен");

            _formAddOutcome.textBoxMoney.Clear();
            _formAddOutcome.richTextBoxComment.Clear();

            _formAddOutcome.dateTimePickerOccurredAt.Value = DateTime.Now;
            _formAddOutcome.comboBoxCategory.SelectedIndex = 0;
        }


        public DialogResult ShowDialogFormEditOutcomeCategories()
        {
            FormEditOutcomeCategories formEditOutcomeCategories = new FormEditOutcomeCategories();

            return formEditOutcomeCategories.ShowDialog();
        }
    }
}
