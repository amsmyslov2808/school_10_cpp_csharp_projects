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

            // У пункта «Все» служебный ID 0, который репозиторий распознаёт при фильтрации.
            _formMain.comboBoxIncomesCategories.Items.Add(new IncomeCategory { Id = 0, Name = "Все" });

            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formMain.comboBoxIncomesCategories.Items.Add(category);
            }

            _formMain.comboBoxIncomesCategories.DisplayMember = "Name";
            _formMain.comboBoxIncomesCategories.SelectedIndex = 0;
        }

        // По умолчанию показываем доходы за текущий месяц с суммой от 0 до 1 000 000.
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

            if (moneyFrom > moneyTo)
            {
                MessageBox.Show($"Введите корректный диапазон суммы дохода. Сумма 'от' не может быть больше суммы 'до'");
                return;
            }

            // Обновляем строки таблицы после проверки дат и обеих границ суммы.
            List<Income> filteredIncomes = _db.GetRepositoryIncomes().GetIncomesByFilters(startDateTime, finishDateTime, categoryId, moneyFrom, moneyTo);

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

        #region Outcome
        public void FillComboBoxOutcomeCategories()
        {
            _formMain.comboBoxOutcomesCategories.Items.Clear();

            // У пункта «Все» служебный ID 0, который репозиторий распознаёт при фильтрации.
            _formMain.comboBoxOutcomesCategories.Items.Add(new OutcomeCategory { Id = 0, Name = "Все" });

            foreach (OutcomeCategory category in _db.GetRepositoryOutcomesCategories().GetAllCategories())
            {
                _formMain.comboBoxOutcomesCategories.Items.Add(category);
            }

            _formMain.comboBoxOutcomesCategories.DisplayMember = "Name";
            _formMain.comboBoxOutcomesCategories.SelectedIndex = 0;
        }

        // По умолчанию показываем расходы за текущий месяц с суммой от 0 до 1 000 000.
        public void SetDefaultOutcomeFilters()
        {
            DateTime startDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0,0,0);
            DateTime finishDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month), 23, 59, 59);

            _formMain.dateTimePickerOutcomesStartDate.Value = startDateTime;
            _formMain.dateTimePickerOutcomesFinishDate.Value = finishDateTime;

            FillComboBoxOutcomeCategories();
            _formMain.comboBoxOutcomesCategories.SelectedIndex = 0;

            _formMain.textBoxOutcomesMoneyFrom.Text = "0";
            _formMain.textBoxOutcomesMoneyTo.Text = "1000000";
        }


        public void RefreshOutcomesDataGridByFilters()
        {
            
            DateTime startDateTime = _formMain.dateTimePickerOutcomesStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerOutcomesFinishDate.Value;

            if (startDateTime > finishDateTime)
            {
                MessageBox.Show($"Введите корректный диапазон дат. Дата 'от' не может быть больше даты 'до'");
                return;
            }


            int categoryId = ((OutcomeCategory)_formMain.comboBoxOutcomesCategories.SelectedItem).Id;


            int moneyFrom = 0;
            if (PresenterUtils.InputInt(_formMain.textBoxOutcomesMoneyFrom.Text, 0, int.MaxValue, out moneyFrom) == false)
            {
                MessageBox.Show($"Введите корректную сумму расхода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            int moneyTo = 0;
            if (PresenterUtils.InputInt(_formMain.textBoxOutcomesMoneyTo.Text, 0, int.MaxValue, out moneyTo) == false)
            {
                MessageBox.Show($"Введите корректную сумму расхода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            if (moneyFrom > moneyTo)
            {
                MessageBox.Show($"Введите корректный диапазон суммы расхода. Сумма 'от' не может быть больше суммы 'до'");
                return;
            }

            // Обновляем строки таблицы после проверки дат и обеих границ суммы.
            List<Outcome> filteredOutcomes = _db.GetRepositoryOutcomes().GetOutcomesByFilters(startDateTime, finishDateTime, categoryId, moneyFrom, moneyTo);

            _formMain.dataGridViewOutcomes.Rows.Clear();

            foreach (Outcome outcome in filteredOutcomes)
            {
                _formMain.dataGridViewOutcomes.Rows.Add(outcome.Id,outcome.OccurredAt, outcome.Category.Name, outcome.Comment, outcome.Money);
            }
        }

        public DialogResult ShowDialogFormAddOutcome()
        { 
            FormAddOutcome formAddOutcome = new FormAddOutcome();
            
            return formAddOutcome.ShowDialog();
        }
        #endregion

        public void SaveDataBeforeClose()
        {
            _db.SaveData();
        }

        public void DeleteSelectedIncome()
        {
            if (_formMain.dataGridViewIncomes.CurrentCell == null)
            {
                MessageBox.Show("Вы не выбрали элемент для удаления!");
                return;
            }

            int id = Convert.ToInt32(_formMain.dataGridViewIncomes.CurrentCell.OwningRow.Cells["ColumnId"].Value);
            if (_db.GetRepositoryIncomes().DeleteIncomeById(id)==true)
            {
                MessageBox.Show("Успешно удалено!");
                this.RefreshIncomesDataGridByFilters();
            } else
            {
                MessageBox.Show("Этого дохода уже нет! Обновите таблицу!");
            }
        }

        public void DeleteSelectedOutcome()
        {
            if (_formMain.dataGridViewOutcomes.CurrentCell == null)
            {
                MessageBox.Show("Вы не выбрали элемент для удаления!");
                return;
            }

            int id = Convert.ToInt32(_formMain.dataGridViewOutcomes.CurrentCell.OwningRow.Cells["ColumnOutcomeId"].Value);
            if (_db.GetRepositoryOutcomes().DeleteOutcomeById(id)==true)
            {
                MessageBox.Show("Успешно удалено!");
                this.RefreshOutcomesDataGridByFilters();
            } else
            {
                MessageBox.Show("Этого расхода уже нет! Обновите таблицу!");
            }
        }


        #region Balance
        public void SetDefaultBalanceDates()
        {
            DateTime startDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
            DateTime finishDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month), 23, 59, 59);

            _formMain.dateTimePickerBalanceStartDate.Value = startDateTime;
            _formMain.dateTimePickerBalanceFinishDate.Value = finishDateTime;
        }

        public void RefreshBalanceTextBoxesFromDateToDate()
        {
            DateTime startDateTime = _formMain.dateTimePickerBalanceStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerBalanceFinishDate.Value;

            if (finishDateTime < startDateTime)
            {
                MessageBox.Show("Введите корректный диапазон дат. Дата 'до' не может быть раньш даты 'от'");
                return;
            }

            int totalIncomes = _db.GetRepositoryIncomes().GetTotalIncomesMoneyFromDateToDate(startDateTime, finishDateTime);

            int totalOutcomes = _db.GetRepositoryOutcomes().GetTotalOutcomesMoneyFromDateToDate(startDateTime, finishDateTime);

            // Баланс за выбранный период равен разнице между общей суммой доходов и расходов.
            int result = totalIncomes - totalOutcomes;

            _formMain.textBoxBalanceTotalIncomes.Text = totalIncomes.ToString();

            _formMain.textBoxBalanceTotalOutcomes.Text = totalOutcomes.ToString();

            _formMain.textBoxBalanceResult.Text = result.ToString();
        }
        #endregion
    }
}
