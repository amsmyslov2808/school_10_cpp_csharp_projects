using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    // Часть Model: общий справочник категорий для доходов и списка выбора во View.
    internal class RepositoryIncomesCategories
    {
        private List<IncomeCategory> _incomesCategories;
        private int _currentId;

        public RepositoryIncomesCategories()
        {
            _incomesCategories = new List<IncomeCategory>();
            _currentId = 0;
        }

        // Назначаем Id до использования категории в Income; начальные категории добавляет Db.
        public void AddCategory(IncomeCategory category)
        {
            _currentId++;
            category.Id = _currentId;
            _incomesCategories.Add(category);
        }

        // Db.FillMockData() связывает доход с уже созданным объектом категории через этот поиск.
        // Если Id не найден, возвращается null.
        public IncomeCategory GetById(int id)
        {
            foreach (IncomeCategory category in _incomesCategories)
            {
                if (category.Id == id)
                {
                    return category;
                }
            }

            return null;
        }

        // Presenter диалога читает этот внутренний список и помещает категории в ComboBox.
        public List<IncomeCategory> GetAllCategories()
        {
            return _incomesCategories;
        }

        // Удаляет только из справочника; ссылки в существующих Income автоматически не меняются.
        public void RemoveCategory(IncomeCategory category)
        {
            _incomesCategories.Remove(category);
        }

    }
}
