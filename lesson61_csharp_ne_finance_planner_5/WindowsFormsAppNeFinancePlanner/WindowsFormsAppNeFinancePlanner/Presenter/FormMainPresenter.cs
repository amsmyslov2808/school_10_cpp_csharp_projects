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
    // Связывает главное окно с хранилищем и управляет отображением доходов.
    internal class FormMainPresenter
    {
        private FormMain _formMain;
        private Db _db;

        // Запоминаем главное окно и общее хранилище приложения.
        public FormMainPresenter(FormMain formMain, Db db)
        {
            _formMain = formMain;
            _db = db;
        }
        #region Income
        // Обновляем список категорий и добавляем пункт «Все» для отключения фильтра по категории.
        public void FillComboBoxIncomeCategories()
        {
            _formMain.comboBoxIncomesCategories.Items.Clear();

            _formMain.comboBoxIncomesCategories.Items.Add(new IncomeCategory { Id = 0, Name = "Все" });

            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formMain.comboBoxIncomesCategories.Items.Add(category);
            }

            // В списке хранятся объекты категорий. Пользователь видит их названия.
            _formMain.comboBoxIncomesCategories.DisplayMember = "Name";
            _formMain.comboBoxIncomesCategories.SelectedIndex = 0;
        }

        // По умолчанию показываем доходы за текущий месяц по всем категориям с суммой от 0 до 1 000 000.
        public void SetDefaultIncomeFilters()
        {
            DateTime startDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0,0,0);
            DateTime finishDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month), 23, 59, 59);

            _formMain.dateTimePickerIncomesStartDate.Value = startDateTime;
            _formMain.dateTimePickerIncomesFinishDate.Value = finishDateTime;

            FillComboBoxIncomeCategories();
            _formMain.comboBoxIncomesCategories.SelectedIndex = 0;

            _formMain.textBoxIncomesMoneyFrom.Text = "0";
            _formMain.textBoxIncomesMoneyTo.Text = "1000000";
        }


        // Читаем значения фильтров из формы и заново заполняем таблицу.
        public void RefreshIncomesDataGridByFilters()
        {
            _formMain.dataGridViewIncomes.Rows.Clear();

            DateTime startDateTime = _formMain.dateTimePickerIncomesStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerIncomesFinishDate.Value;
            
            int categoryId = ((IncomeCategory)_formMain.comboBoxIncomesCategories.SelectedItem).Id;
           
            int moneyFrom = int.Parse(_formMain.textBoxIncomesMoneyFrom.Text);
            int moneyTo = int.Parse(_formMain.textBoxIncomesMoneyTo.Text);

            // Репозиторий возвращает только записи, подходящие под заданные фильтры.
            List<Income> filteredIncomes = _db.GetRepositoryIncomes().GetIncomesByFilters(startDateTime, finishDateTime, categoryId, moneyFrom, moneyTo);

            foreach (Income income in filteredIncomes)
            {
                // Передаём значения в порядке столбцов таблицы.
                _formMain.dataGridViewIncomes.Rows.Add(income.Id,income.OccurredAt, income.Category.Name, income.Comment, income.Money);
            }
        }

        // Открываем окно добавления как модальное и возвращаем результат его закрытия.
        public DialogResult ShowDialogFormAddIncome()
        { 
            FormAddIncome formAddIncome = new FormAddIncome();
            FormAddIncomePresenter formAddIncomePresenter = new FormAddIncomePresenter(formAddIncome, _db);

            return formAddIncome.ShowDialog();
        }
        #endregion

        // Записываем доходы и категории на диск перед завершением работы.
        public void SaveDataBeforeClose()
        {
            _db.SaveData();
        }
    }
}
