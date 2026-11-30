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

            // Пункт «Все» с ID 0 позволяет показать доходы из любой категории.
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
            // По умолчанию берём текущий месяц с полуночи первого дня до 23:59:59 последнего.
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
            _formMain.dataGridViewIncomes.Rows.Clear();

            DateTime startDateTime = _formMain.dateTimePickerIncomesStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerIncomesFinishDate.Value;
            
            int categoryId = ((IncomeCategory)_formMain.comboBoxIncomesCategories.SelectedItem).Id;
           
            int moneyFrom = int.Parse(_formMain.textBoxIncomesMoneyFrom.Text);
            int moneyTo = int.Parse(_formMain.textBoxIncomesMoneyTo.Text);

            // Репозиторий отбирает доходы, а презентер добавляет подходящие записи в таблицу.
            List<Income> filteredIncomes = _db.GetRepositoryIncomes().GetIncomesByFilters(startDateTime, finishDateTime, categoryId, moneyFrom, moneyTo);

            foreach (Income income in filteredIncomes)
            {
                _formMain.dataGridViewIncomes.Rows.Add(income.Id,income.OccurredAt, income.Category.Name, income.Comment, income.Money);
            }
        }

        public DialogResult ShowDialogFormAddIncome()
        { 
            FormAddIncome formAddIncome = new FormAddIncome();
            FormAddIncomePresenter formAddIncomePresenter = new FormAddIncomePresenter(formAddIncome, _db);

            // Ждём закрытия окна добавления, чтобы главная форма могла обработать результат.
            return formAddIncome.ShowDialog();
        }
        #endregion

        public void SaveDataBeforeClose()
        {
            _db.SaveData();
        }
    }
}
