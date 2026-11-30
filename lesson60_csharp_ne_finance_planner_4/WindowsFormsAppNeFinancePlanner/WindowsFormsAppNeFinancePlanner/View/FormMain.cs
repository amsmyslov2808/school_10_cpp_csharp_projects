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
            // При открытии формы связываем её с презентером и заполняем таблицу по начальным фильтрам.
            _presenter = new FormMainPresenter(this, Db.GetInstance());

            _presenter.SetDefaultIncomeFilters();

            _presenter.RefreshIncomesDataGridByFilters();
        }

        private void buttonIncomesAddNewIncome_Click(object sender, EventArgs e)
        {
            // Обновляем таблицу по текущим фильтрам, когда диалог возвращает OK.
            if (_presenter.ShowDialogFormAddIncome() == DialogResult.OK)
            {
                _presenter.RefreshIncomesDataGridByFilters();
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

        // Кнопка сброса возвращает начальные значения и сразу обновляет таблицу.
        private void buttonIncomesResetFilters_Click(object sender, EventArgs e)
        {
            _presenter.SetDefaultIncomeFilters();
            _presenter.RefreshIncomesDataGridByFilters();
        }
    }
}
