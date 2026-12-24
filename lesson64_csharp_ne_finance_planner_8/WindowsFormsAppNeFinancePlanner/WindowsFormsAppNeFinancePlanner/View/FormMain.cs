using System;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Presenter;

namespace WindowsFormsAppNeFinancePlanner
{
    /// <summary>
    /// Только логика приложения.
    /// Оформление формы лежит в FormMain.Designer.cs (свойства компонентов)
    /// </summary>
    public partial class FormMain : Form
    {
        // Обработчики передают события формы презентеру, который запрашивает данные и обновляет таблицы.
        private FormMainPresenter _presenter;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            _presenter = new FormMainPresenter(this, Db.GetInstance());

            _presenter.SetDefaultIncomeFilters();

            _presenter.RefreshIncomesDataGridByFilters();

            _presenter.SetDefaultOutcomeFilters();

            _presenter.RefreshOutcomesDataGridByFilters();

            _presenter.SetDefaultBalanceDates();

            _presenter.RefreshBalanceTextBoxesFromDateToDate();

            _presenter.RefreshChartBalanceIncomes();

            _presenter.RefreshChartBalanceOutcomes();
        }

        private void buttonIncomesAddNewIncome_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormAddIncome() == DialogResult.OK)
            {
                _presenter.RefreshIncomesDataGridByFilters();

                _presenter.FillComboBoxIncomeCategories();
            }
        }

        private void buttonOutcomesAddNewOutcome_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormAddOutcome() == DialogResult.OK)
            {
                _presenter.RefreshOutcomesDataGridByFilters();

                _presenter.FillComboBoxOutcomeCategories();
            }
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            _presenter.SaveDataBeforeClose();
        }

        private void buttonIncomesShowResult_Click(object sender, EventArgs e)
        {
            _presenter.RefreshIncomesDataGridByFilters();
        }

        private void buttonIncomesResetFilters_Click(object sender, EventArgs e)
        {
            _presenter.SetDefaultIncomeFilters();

            _presenter.RefreshIncomesDataGridByFilters();
        }

        private void buttonOutcomesShowResult_Click(object sender, EventArgs e)
        {
            _presenter.RefreshOutcomesDataGridByFilters();
        }

        private void buttonOutcomesResetFilters_Click(object sender, EventArgs e)
        {
            _presenter.SetDefaultOutcomeFilters();

            _presenter.RefreshOutcomesDataGridByFilters();
        }

        private void buttonDeleteSelectedIncome_Click(object sender, EventArgs e)
        {
            _presenter.DeleteSelectedIncome();
        }

        private void buttonDeleteSelectedOutcome_Click(object sender, EventArgs e)
        {
            _presenter.DeleteSelectedOutcome();
        }

        private void buttonBalanceShowResult_Click(object sender, EventArgs e)
        {
            _presenter.RefreshBalanceTextBoxesFromDateToDate();

            _presenter.RefreshChartBalanceIncomes();
            _presenter.RefreshChartBalanceOutcomes();
        }

        private void buttonBalanceResetDates_Click(object sender, EventArgs e)
        {
            _presenter.SetDefaultBalanceDates();

            _presenter.RefreshBalanceTextBoxesFromDateToDate();
            _presenter.RefreshChartBalanceIncomes();
            _presenter.RefreshChartBalanceOutcomes();
        }

        private void buttonExportBalanceStatistic_Click(object sender, EventArgs e)
        {
            _presenter.ExportBalanceStatisticToTxtFile();
        }
    }
}
