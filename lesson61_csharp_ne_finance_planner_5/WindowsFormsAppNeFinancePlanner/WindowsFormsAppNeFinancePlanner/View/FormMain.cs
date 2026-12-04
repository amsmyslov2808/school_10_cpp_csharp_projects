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

        // Создаём и настраиваем элементы управления кодом из файла конструктора формы.
        public FormMain()
        {
            InitializeComponent();
        }

        // При открытии окна задаём начальные фильтры и показываем подходящие доходы.
        private void FormMain_Load(object sender, EventArgs e)
        {
            _presenter = new FormMainPresenter(this, Db.GetInstance());

            _presenter.SetDefaultIncomeFilters();

            _presenter.RefreshIncomesDataGridByFilters();
        }

        // Обновляем таблицу, когда окно добавления возвращает OK.
        private void buttonIncomesAddNewIncome_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormAddIncome() == DialogResult.OK)
            {
                _presenter.RefreshIncomesDataGridByFilters();
            }
        }

        // После закрытия главного окна сохраняем данные на диск.
        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            _presenter.SaveDataBeforeClose();
        }

        // Применяем значения, которые сейчас указаны в полях фильтра.
        private void buttonIncomesShowResult_Click(object sender, EventArgs e)
        {
            _presenter.RefreshIncomesDataGridByFilters();
        }

        // Возвращаем настройки по умолчанию и сразу применяем их.
        private void buttonIncomesResetFilters_Click(object sender, EventArgs e)
        {
            _presenter.SetDefaultIncomeFilters();
            _presenter.RefreshIncomesDataGridByFilters();
        }
    }
}
