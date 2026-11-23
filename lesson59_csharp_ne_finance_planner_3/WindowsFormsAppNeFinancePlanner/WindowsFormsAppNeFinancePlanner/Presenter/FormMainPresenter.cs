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
    // Presenter связывает главную View с Model: читает доходы и управляет их отображением.
    // В этой реализации нет интерфейса View: Presenter обращается к контролам конкретной формы.
    internal class FormMainPresenter
    {
        // View отвечает за интерфейс, Db предоставляет доступ к репозиториям Model.
        private FormMain _formMain;
        private Db _db;

        public FormMainPresenter(FormMain formMain, Db db)
        {
            _formMain = formMain;
            _db = db;
        }

        // Вызывается при открытии главной формы и после OK из диалога добавления.
        public void RefreshIncomesDataGrid()
        {
            // Перестраиваем таблицу по текущей Model, чтобы строки не дублировались.
            _formMain.dataGridViewIncomes.Rows.Clear();

            // Сущность Income содержит категорию как объект; для таблицы берем ее Name.
            foreach(Income income in _db.GetRepositoryIncomes().GetAllIncomes())
            {
                _formMain.dataGridViewIncomes.Rows.Add(income.Id,income.OccurredAt, income.Category.Name, income.Comment, income.Money);
            }
        }

        public DialogResult ShowDialogFormAddIncome()
        { 
            FormAddIncome formAddIncome = new FormAddIncome();
            // Здесь создается дополнительный Presenter, но он не используется.
            // Рабочий Presenter диалог создает сам в FormAddIncome_Load через тот же Db.GetInstance().
            FormAddIncomePresenter formAddIncomePresenter = new FormAddIncomePresenter(formAddIncome, _db);

            // Модальный вызов ждет закрытия диалога и передает его результат главной View.
            return formAddIncome.ShowDialog();
        }

    }
}
