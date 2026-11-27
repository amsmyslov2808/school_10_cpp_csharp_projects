using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.Model.Repository;

namespace WindowsFormsAppNeFinancePlanner.Model
{
    // Общее для обеих форм хранилище репозиториев доходов и их категорий.
    internal class Db
    {
        // Единственный экземпляр создаётся при первом обращении к хранилищу.
        private static Db _instance = null;

        // Возвращает общий экземпляр, чтобы обе формы работали с одними данными.
        public static Db GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Db();
            }
            return _instance;
        }


        // В этом репозитории хранятся записи о доходах.
        private RepositoryIncomes _repositoryIncomes;
        // В этом репозитории хранятся категории, на которые ссылаются доходы.
        private RepositoryIncomesCategories _repositoryIncomesCategories;

        // Создаёт пустые репозитории и загружает данные с диска.
        private Db()
        {
            _repositoryIncomes = new RepositoryIncomes();
            _repositoryIncomesCategories = new RepositoryIncomesCategories();

            LoadData();
        }

        // Даёт презентерам доступ к операциям с доходами.
        public RepositoryIncomes GetRepositoryIncomes()
        {
            return _repositoryIncomes;
        }

        // Даёт презентерам доступ к списку категорий.
        public RepositoryIncomesCategories GetRepositoryIncomesCategories()
        {
            return _repositoryIncomesCategories;
        }

        private void LoadData()
        {
            // Эти категории используются, если файла категорий ещё нет.
            List<IncomeCategory> mockCategories = new List<IncomeCategory>()
            {
                new IncomeCategory { Name = "Зарплата" },
                new IncomeCategory { Name = "Подарки" },
                new IncomeCategory { Name = "Фриланс" }
            };

            // Сначала загружаем категории, чтобы при чтении доходов найти их по идентификаторам.
            _repositoryIncomesCategories.LoadData("incomes_categories.txt", mockCategories);
            
            _repositoryIncomes.LoadData("incomes.txt", _repositoryIncomesCategories);
        }

        // Записывает категории и доходы в отдельные текстовые файлы.
        public void SaveData()
        {
            _repositoryIncomesCategories.SaveData("incomes_categories.txt");

            _repositoryIncomes.SaveData("incomes.txt");
        }


    }
}
