using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.Model.Repository;

namespace WindowsFormsAppNeFinancePlanner.Model
{
    // Общий объект хранилища позволяет всем формам работать с одними и теми же репозиториями.
    internal class Db
    {
        private static Db _instance = null;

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

        public RepositoryOutcomes GetRepositoryOutcomes()
        {
            return _repositoryOutcomes;
        }

        public RepositoryOutcomesCategories GetRepositoryOutcomesCategories()
        {
            return _repositoryOutcomesCategories;
        }

        // Сначала загружаем справочники категорий, чтобы при чтении операций найти их категории по ID.
        private void LoadData()
        {
            List<IncomeCategory> defaultIncomeCategories = new List<IncomeCategory>()
            {
                new IncomeCategory { Name = "Зарплата" },
                new IncomeCategory { Name = "Подарки" },
                new IncomeCategory { Name = "Фриланс" }
            };

            _repositoryIncomesCategories.LoadData("incomes_categories.txt", defaultIncomeCategories);
            
            _repositoryIncomes.LoadData("incomes.txt", _repositoryIncomesCategories);

            List<OutcomeCategory> defaultOutcomeCategories = new List<OutcomeCategory>()
            {
                new OutcomeCategory { Name = "Еда" },
                new OutcomeCategory { Name = "Транспорт" },
                new OutcomeCategory { Name = "Здоровье" },
                new OutcomeCategory { Name = "Развлечения" },
                new OutcomeCategory { Name = "Жильё" }
            };

            _repositoryOutcomesCategories.LoadData("outcome_categories.txt", defaultOutcomeCategories);

            _repositoryOutcomes.LoadData("outcome.txt", _repositoryOutcomesCategories);
        }

        // При закрытии главной формы сохраняем справочники и операции в текстовые файлы рабочей папки.
        public void SaveData()
        {
            _repositoryIncomesCategories.SaveData("incomes_categories.txt");

            _repositoryIncomes.SaveData("incomes.txt");

            _repositoryOutcomesCategories.SaveData("outcome_categories.txt");

            _repositoryOutcomes.SaveData("outcome.txt");
        }


    }
}
