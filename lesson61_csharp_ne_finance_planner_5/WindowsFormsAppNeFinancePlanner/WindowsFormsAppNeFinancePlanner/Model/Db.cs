using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.Model.Repository;

namespace WindowsFormsAppNeFinancePlanner.Model
{
    // Общий объект доступа к репозиториям доходов и их категорий.
    internal class Db
    {
        private static Db _instance = null;

        // Создаём объект при первом обращении и затем возвращаем тот же экземпляр всем формам.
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

        // Создаём репозитории и загружаем данные с диска при первом запуске хранилища.
        private Db()
        {
            _repositoryIncomes = new RepositoryIncomes();
            _repositoryIncomesCategories = new RepositoryIncomesCategories();

            LoadData();
        }

        // Возвращаем репозиторий с записями о доходах.
        public RepositoryIncomes GetRepositoryIncomes()
        {
            return _repositoryIncomes;
        }

        // Возвращаем справочник категорий, общий для всех окон.
        public RepositoryIncomesCategories GetRepositoryIncomesCategories()
        {
            return _repositoryIncomesCategories;
        }

        // Используем начальные категории, если файл справочника ещё отсутствует.
        private void LoadData()
        {
            List<IncomeCategory> defaultIncomeCategories = new List<IncomeCategory>()
            {
                new IncomeCategory { Name = "Зарплата" },
                new IncomeCategory { Name = "Подарки" },
                new IncomeCategory { Name = "Фриланс" }
            };

            _repositoryIncomesCategories.LoadData("incomes_categories.txt", defaultIncomeCategories);
            
            // Загружаем доходы после категорий, чтобы связать записи по идентификаторам.
            _repositoryIncomes.LoadData("incomes.txt", _repositoryIncomesCategories);
        }

        // Сохраняем оба списка в отдельных текстовых файлах в рабочей папке приложения.
        public void SaveData()
        {
            _repositoryIncomesCategories.SaveData("incomes_categories.txt");

            _repositoryIncomes.SaveData("incomes.txt");
        }


    }
}
