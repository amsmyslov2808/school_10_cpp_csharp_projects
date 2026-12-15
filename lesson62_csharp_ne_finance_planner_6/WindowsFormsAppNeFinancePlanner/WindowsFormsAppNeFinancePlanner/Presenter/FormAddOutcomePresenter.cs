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
    // Заполняет форму добавления расхода и сохраняет проверенную запись в общий репозиторий.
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

            // В списке видно название, а SelectedItem возвращает объект категории.
            _formAddOutcome.comboBoxCategory.DisplayMember = "Name";
            if (_formAddOutcome.comboBoxCategory.Items.Count > 0)
            {
                _formAddOutcome.comboBoxCategory.SelectedIndex = 0;
            }

        }

        public void AddOutcome()
        {
            // До записи проверяем дату, категорию, сумму и длину комментария.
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

            // Минимальная длина 0 разрешает оставить комментарий пустым.
            string comment = string.Empty;

            if (PresenterUtils.InputString(_formAddOutcome.richTextBoxComment.Text, 0, 100, out comment) == false)
            {
                MessageBox.Show($"Введите корректный комментарий. Длина комментария должна быть от 0 до 100 символов");
                return;
            }

            _db.GetRepositoryOutcomes().AddOutcome(new Outcome
            {
                OccurredAt = occurredAt,
                Category = category,
                Comment = comment,
                Money = money
            });

            MessageBox.Show("Расход успешно добавлен");

            // После сохранения готовим форму к вводу следующего расхода.
            _formAddOutcome.textBoxMoney.Clear();
            _formAddOutcome.richTextBoxComment.Clear();

            _formAddOutcome.dateTimePickerOccurredAt.Value = DateTime.Now;
            _formAddOutcome.comboBoxCategory.SelectedIndex = 0;
        }


        // Результат редактора подсказывает форме, когда перечитать список категорий.
        public DialogResult ShowDialogFormEditOutcomeCategories()
        {
            FormEditOutcomeCategories formEditOutcomeCategories = new FormEditOutcomeCategories();

            return formEditOutcomeCategories.ShowDialog();
        }
    }
}
