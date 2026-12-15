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

            // Заполняем вкладку расходов с фильтрами по умолчанию при открытии окна.
            _presenter.SetDefaultOutcomeFilters();

            _presenter.RefreshOutcomesDataGridByFilters();
        }

        private void buttonIncomesAddNewIncome_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormAddIncome() == DialogResult.OK)
            {
                _presenter.RefreshIncomesDataGridByFilters();
            }
        }

        private void buttonOutcomesAddNewOutcome_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormAddOutcome() == DialogResult.OK)
            {
                // После редактирования справочника сохраняем выбранную категорию, если она ещё есть.
                object selectedCategory = comboBoxOutcomesCategories.SelectedItem;
                _presenter.FillComboBoxOutcomeCategories();
                // Если прежнего пункта уже нет, выбираем «Все» в начале списка.
                comboBoxOutcomesCategories.SelectedIndex = Math.Max(0, comboBoxOutcomesCategories.Items.IndexOf(selectedCategory));

                _presenter.RefreshOutcomesDataGridByFilters();
            }
        }

        // Формы меняют общие списки в памяти. На диск записываем их при закрытии главного окна.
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

        // Сбрасываем поля и сразу обновляем таблицу по значениям по умолчанию.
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
    }
}
