using System;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Presenter;

namespace WindowsFormsAppNeFinancePlanner
{
    /// <summary>
    /// Главная View: принимает действия пользователя и передает их Presenter.
    /// Presenter получает данные из Model и заполняет таблицу этой формы.
    /// Разметку, свойства компонентов и подписки на события создает FormMain.Designer.cs.
    /// </summary>
    public partial class FormMain : Form
    {
        // View хранит своего посредника; к репозиториям обработчики кнопок не обращаются.
        private FormMainPresenter _presenter;

        public FormMain()
        {
            // Создаем элементы интерфейса и подключаем обработчики событий из Designer.
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // Передаем Presenter эту View и общий объект Model: обе формы работают с одними данными.
            _presenter = new FormMainPresenter(this, Db.GetInstance());
            // Первичная загрузка: Model -> Presenter -> строки таблицы View.
            _presenter.RefreshIncomesDataGrid();
        }

        private void buttonIncomesAddNewIncome_Click(object sender, EventArgs e)
        {
            // Диалог сообщает результат через DialogResult; после OK заново читаем доходы из Model.
            if (_presenter.ShowDialogFormAddIncome() == DialogResult.OK)
            {
                _presenter.RefreshIncomesDataGrid();
            }
        }
    }
}
