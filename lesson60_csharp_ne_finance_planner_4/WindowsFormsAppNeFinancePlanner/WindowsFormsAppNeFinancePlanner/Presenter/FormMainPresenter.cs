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
    // Связывает главную форму с хранилищем и управляет списком доходов.
    internal class FormMainPresenter
    {
        // Главная форма, таблицу которой обновляет презентер.
        private FormMain _formMain;
        // Общее хранилище для чтения и сохранения доходов.
        private Db _db;

        // Получает форму и хранилище для работы с её данными.
        public FormMainPresenter(FormMain formMain, Db db)
        {
            _formMain = formMain;
            _db = db;
        }

        // Заново заполняет таблицу из репозитория доходов.
        public void RefreshIncomesDataGrid()
        {
            _formMain.dataGridViewIncomes.Rows.Clear();

            // Для каждой записи передаём значения в порядке столбцов таблицы.
            foreach(Income income in _db.GetRepositoryIncomes().GetAllIncomes())
            {
                _formMain.dataGridViewIncomes.Rows.Add(income.Id,income.OccurredAt, income.Category.Name, income.Comment, income.Money);
            }
        }

        // Открывает окно добавления дохода и возвращает результат диалога.
        public DialogResult ShowDialogFormAddIncome()
        { 
            FormAddIncome formAddIncome = new FormAddIncome();
            FormAddIncomePresenter formAddIncomePresenter = new FormAddIncomePresenter(formAddIncome, _db);

            return formAddIncome.ShowDialog();
        }

        // Сохраняет данные при закрытии главной формы.
        public void SaveDataBeforeClose()
        {
            _db.SaveData();
        }
    }
}
