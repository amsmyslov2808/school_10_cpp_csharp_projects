using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    // Часть Model: хранит доходы и предоставляет операции над ними, не зная о View.
    internal class RepositoryIncomes
    {
        // Список существует только в памяти; общим для форм его делает единственный экземпляр Db.
        private List<Income> _incomes;
        private int _currentId;

        public RepositoryIncomes()
        {
            _incomes = new List<Income>();
            _currentId = 0;
        }

        public void AddIncome(Income income)
        {
            // Id назначает хранилище, поэтому Presenter передает новую сущность без номера.
            _currentId++;
            income.Id = _currentId;

            _incomes.Add(income);
        }

        // Главный Presenter читает этот список для заполнения таблицы.
        // Возвращается сам внутренний список, а не копия: его изменения затронут Model.
        public List<Income> GetAllIncomes()
        {
            return _incomes;
        }

    }
}
