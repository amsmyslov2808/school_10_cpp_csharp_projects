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

            // В списке видно название, а из SelectedItem можно получить саму категорию.
            _formAddIncome.comboBoxCategory.DisplayMember = "Name";
            _formAddIncome.comboBoxCategory.SelectedIndex = 0;

        }

        public void AddIncome()
        {
            //todo : добавить проверку на пустые значения

            if (_formAddIncome.textBoxMoney.Text == "")
            {
                MessageBox.Show("Введите сумму дохода");
                return;
            }


            DateTime occurredAt = _formAddIncome.dateTimePickerOccurredAt.Value;

            IncomeCategory category = (IncomeCategory)_formAddIncome.comboBoxCategory.SelectedItem;

            string comment = _formAddIncome.richTextBoxComment.Text;

            int money = int.Parse(_formAddIncome.textBoxMoney.Text);

            _db.GetRepositoryIncomes().AddIncome(new Income
            {
                OccurredAt = occurredAt,
                Category = category,
                Comment = comment,
                Money = money
            });
        }

        public DialogResult ShowDialogFormEditIncomeCategories()
        {
            FormEditIncomeCategories formEditIncomeCategories = new FormEditIncomeCategories();

            return formEditIncomeCategories.ShowDialog();
        }
    }
}
