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
    internal class FormMainPresenter
    {
        private FormMain _formMain;
        private Db _db;

        public FormMainPresenter(FormMain formMain, Db db)
        {
            _formMain = formMain;
            _db = db;
        }
        #region Income
        public void FillComboBoxIncomeCategories()
        {
            _formMain.comboBoxIncomesCategories.Items.Clear();

            // Пункт «Все» нужен только для фильтра и отсутствует в справочнике.
            _formMain.comboBoxIncomesCategories.Items.Add(new IncomeCategory { Id = 0, Name = "Все" });

            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formMain.comboBoxIncomesCategories.Items.Add(category);
            }

            _formMain.comboBoxIncomesCategories.DisplayMember = "Name";
            _formMain.comboBoxIncomesCategories.SelectedIndex = 0;
        }

        public void SetDefaultIncomeFilters()
        {
            // По умолчанию показываем доходы за текущий календарный месяц.
            DateTime startDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0,0,0);
            DateTime finishDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month), 23, 59, 59);

            _formMain.dateTimePickerIncomesStartDate.Value = startDateTime;
            _formMain.dateTimePickerIncomesFinishDate.Value = finishDateTime;

            FillComboBoxIncomeCategories();
            _formMain.comboBoxIncomesCategories.SelectedIndex = 0;

            _formMain.textBoxIncomesMoneyFrom.Text = "0";
            _formMain.textBoxIncomesMoneyTo.Text = "1000000";
        }


        public void RefreshIncomesDataGridByFilters()
        {
            
            DateTime startDateTime = _formMain.dateTimePickerIncomesStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerIncomesFinishDate.Value;

            if (startDateTime > finishDateTime)
            {
                MessageBox.Show($"Введите корректный диапазон дат. Дата 'от' не может быть больше даты 'до'");
                return;
            }


            int categoryId = ((IncomeCategory)_formMain.comboBoxIncomesCategories.SelectedItem).Id;


            int moneyFrom = 0;
            if (PresenterUtils.InputInt(_formMain.textBoxIncomesMoneyFrom.Text, 0, int.MaxValue, out moneyFrom) == false)
            {
                MessageBox.Show($"Введите корректную сумму дохода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            int moneyTo = 0;
            if (PresenterUtils.InputInt(_formMain.textBoxIncomesMoneyTo.Text, 0, int.MaxValue, out moneyTo) == false)
            {
                MessageBox.Show($"Введите корректную сумму дохода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            // Помимо проверки каждой суммы проверяем порядок границ диапазона.
            if (moneyFrom > moneyTo)
            {
                MessageBox.Show($"Введите корректный диапазон суммы дохода. Сумма 'от' не может быть больше суммы 'до'");
                return;
            }

            List<Income> filteredIncomes = _db.GetRepositoryIncomes().GetIncomesByFilters(startDateTime, finishDateTime, categoryId, moneyFrom, moneyTo);

            // Обновляем таблицу только после успешной проверки всех фильтров.
            _formMain.dataGridViewIncomes.Rows.Clear();

            foreach (Income income in filteredIncomes)
            {
                _formMain.dataGridViewIncomes.Rows.Add(income.Id,income.OccurredAt, income.Category.Name, income.Comment, income.Money);
            }
        }

        public DialogResult ShowDialogFormAddIncome()
        { 
            FormAddIncome formAddIncome = new FormAddIncome();
            
            return formAddIncome.ShowDialog();
        }
        #endregion

        public void SaveDataBeforeClose()
        {
            _db.SaveData();
        }
    }
}
