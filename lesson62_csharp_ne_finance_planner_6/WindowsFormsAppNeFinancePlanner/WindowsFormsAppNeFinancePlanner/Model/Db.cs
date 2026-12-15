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
        private RepositoryOutcomes _repositoryOutcomes;
        private RepositoryOutcomesCategories _repositoryOutcomesCategories;

        private Db()
        {
            _repositoryIncomes = new RepositoryIncomes();
            _repositoryIncomesCategories = new RepositoryIncomesCategories();
            _repositoryOutcomes = new RepositoryOutcomes();
            _repositoryOutcomesCategories = new RepositoryOutcomesCategories();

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

        // Все окна расходов используют один список операций в памяти.
        public RepositoryOutcomes GetRepositoryOutcomes()
        {
            return _repositoryOutcomes;
        }

        // Редактор и фильтры получают категории из общего справочника расходов.
        public RepositoryOutcomesCategories GetRepositoryOutcomesCategories()
        {
            return _repositoryOutcomesCategories;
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

            // При первом запуске эти категории заполняют справочник расходов.
            List<OutcomeCategory> defaultOutcomeCategories = new List<OutcomeCategory>()
            {
                new OutcomeCategory { Name = "Еда" },
                new OutcomeCategory { Name = "Транспорт" },
                new OutcomeCategory { Name = "Здоровье" },
                new OutcomeCategory { Name = "Развлечения" },
                new OutcomeCategory { Name = "Жильё" }
            };

            _repositoryOutcomesCategories.LoadData("outcome_categories.txt", defaultOutcomeCategories);

            // Загружаем расходы после справочника, чтобы найти категорию каждой операции по ID.
            _repositoryOutcomes.LoadData("outcome.txt", _repositoryOutcomesCategories);
        }

        public void SaveData()
        {
            _repositoryIncomesCategories.SaveData("incomes_categories.txt");

            _repositoryIncomes.SaveData("incomes.txt");

            // Сохраняем расходы и их справочник в отдельных файлах.
            _repositoryOutcomesCategories.SaveData("outcome_categories.txt");

            _repositoryOutcomes.SaveData("outcome.txt");
        }


    }
}
