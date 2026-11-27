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
        // Презентер связывает главную форму с данными приложения.
        private FormMainPresenter _presenter;

        public FormMain()
        {
            // Создаёт элементы формы и подключает обработчики событий из файла дизайнера.
            InitializeComponent();
        }

        // При загрузке формы подключаем общее хранилище и показываем сохранённые доходы.
        private void FormMain_Load(object sender, EventArgs e)
        {
            _presenter = new FormMainPresenter(this, Db.GetInstance());
            _presenter.RefreshIncomesDataGrid();
        }

        // Открываем окно добавления и обновляем таблицу, если окно вернуло OK.
        private void buttonIncomesAddNewIncome_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormAddIncome() == DialogResult.OK)
            {
                _presenter.RefreshIncomesDataGrid();
            }
        }

        // При закрытии главной формы сохраняем данные через презентер.
        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            _presenter.SaveDataBeforeClose();
        }
    }
}
