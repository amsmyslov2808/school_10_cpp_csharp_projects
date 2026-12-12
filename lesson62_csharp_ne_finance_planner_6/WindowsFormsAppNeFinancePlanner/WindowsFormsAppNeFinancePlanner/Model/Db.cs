using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.Model.Repository;

namespace WindowsFormsAppNeFinancePlanner.Model
{
    internal class Db
    {
        private static Db _instance = null;

        // Все формы работают с одними и теми же репозиториями в памяти.
        public static Db GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Db();
            }
            return _instance;
        }


        private RepositoryIncomes _repositoryIncomes;
        private RepositoryIncomesCategories _repositoryIncomesCategories;

        private Db()
        {
            _repositoryIncomes = new RepositoryIncomes();
            _repositoryIncomesCategories = new RepositoryIncomesCategories();

            LoadData();
        }

        public RepositoryIncomes GetRepositoryIncomes()
        {
            return _repositoryIncomes;
        }

        public RepositoryIncomesCategories GetRepositoryIncomesCategories()
        {
            return _repositoryIncomesCategories;
        }

        private void LoadData()
        {
            // Начальные категории используются, когда файл справочника ещё отсутствует.
            List<IncomeCategory> defaultIncomeCategories = new List<IncomeCategory>()
            {
                new IncomeCategory { Name = "Зарплата" },
                new IncomeCategory { Name = "Подарки" },
                new IncomeCategory { Name = "Фриланс" }
            };

            _repositoryIncomesCategories.LoadData("incomes_categories.txt", defaultIncomeCategories);
            
            // Сначала загружаем справочник, чтобы связать каждый доход с категорией по её ID.
            _repositoryIncomes.LoadData("incomes.txt", _repositoryIncomesCategories);
        }

        public void SaveData()
        {
            _repositoryIncomesCategories.SaveData("incomes_categories.txt");

            _repositoryIncomes.SaveData("incomes.txt");
        }


    }
}
