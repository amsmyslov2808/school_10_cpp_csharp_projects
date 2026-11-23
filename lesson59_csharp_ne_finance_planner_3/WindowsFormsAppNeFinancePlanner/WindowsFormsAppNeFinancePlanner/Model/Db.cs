using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.Model.Repository;

namespace WindowsFormsAppNeFinancePlanner.Model
{
    // Model: общая точка доступа к репозиториям. Несмотря на имя Db, данные хранятся в памяти.
    // Model не знает о формах и Presenter; интерфейс обращается к ней через Presenter.
    internal class Db
    {
        private static Db _instance = null;

        // Singleton: обе формы получают один Db и видят одни и те же доходы и категории.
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

        // Закрытый конструктор не позволяет формам случайно создать независимые хранилища.
        private Db()
        {
            _repositoryIncomes = new RepositoryIncomes();
            _repositoryIncomesCategories = new RepositoryIncomesCategories();

            // Начальные учебные данные создаются один раз за запуск, при первом GetInstance().
            FillMockData();
        }

        // Presenter использует этот репозиторий для чтения списка и добавления доходов.
        public RepositoryIncomes GetRepositoryIncomes()
        {
            return _repositoryIncomes;
        }

        // Репозиторий категорий служит источником данных для ComboBox диалога.
        public RepositoryIncomesCategories GetRepositoryIncomesCategories()
        {
            return _repositoryIncomesCategories;
        }

        // Сначала создаем категории, затем связываем доходы с ними по Id.
        // При завершении приложения данные исчезают: сохранения в файл или настоящую БД пока нет.
        private void FillMockData()
        {
            _repositoryIncomesCategories.AddCategory(new IncomeCategory { Name = "Зарплата" });
            _repositoryIncomesCategories.AddCategory(new IncomeCategory { Name = "Фриланс" });

            _repositoryIncomes.AddIncome(new Income
            {
                OccurredAt = DateTime.Now,
                Category = _repositoryIncomesCategories.GetById(1),
                Comment = "Зарплата за июнь",
                Money = 100000
            });

            _repositoryIncomes.AddIncome(new Income
            {
                OccurredAt = DateTime.Now,
                Category = _repositoryIncomesCategories.GetById(2),
                Comment = "Фриланс за июнь",
                Money = 50000
            });

        }


    }
}
