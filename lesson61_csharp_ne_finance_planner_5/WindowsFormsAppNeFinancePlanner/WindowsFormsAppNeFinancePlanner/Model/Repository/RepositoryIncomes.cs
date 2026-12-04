using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    // Хранит доходы в памяти, фильтрует их и читает или записывает текстовый файл.
    internal class RepositoryIncomes
    {
        private List<Income> _incomes;
        // Последний выданный идентификатор сохраняется между запусками.
        private int _currentId;

        // Начинаем с пустого списка и нулевого счётчика идентификаторов.
        public RepositoryIncomes()
        {
            _incomes = new List<Income>();
            _currentId = 0;
        }

        // Выдаём записи следующий идентификатор и добавляем её в список.
        public void AddIncome(Income income)
        {
            _currentId++;
            income.Id = _currentId;

            _incomes.Add(income);
        }

        // Возвращаем весь список доходов без фильтрации.
        public List<Income> GetAllIncomes()
        {
            return _incomes;
        }

        // Отбираем доходы по дате, категории и сумме. Границы даты и суммы включены.
        public List<Income> GetIncomesByFilters(DateTime startDateTime, DateTime finishDateTime, int categoryId, int moneyFrom, int moneyTo)
        {
            List<Income> filteredIncomes = new List<Income>();

            foreach (Income income in _incomes)
            {
                if (income.OccurredAt < startDateTime || income.OccurredAt > finishDateTime)
                {
                    continue;
                }

                // Идентификатор 0 соответствует пункту «Все» и отключает фильтр по категории.
                if (categoryId != 0 && income.Category.Id != categoryId)
                {
                    continue;
                }

                if (income.Money < moneyFrom || income.Money > moneyTo)
                {
                    continue;
                }

                filteredIncomes.Add(income);
            }

            return filteredIncomes;
        }

        // В первых двух строках файла хранятся число записей и последний выданный идентификатор.
        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            writer.WriteLine(_incomes.Count);
            writer.WriteLine(_currentId);

            foreach (Income income in _incomes)
            {
                // Каждый доход занимает пять строк. Категорию записываем по её идентификатору.
                writer.WriteLine(income.Id);
                writer.WriteLine(income.OccurredAt);
                writer.WriteLine(income.Category.Id);
                writer.WriteLine(income.Comment);
                writer.WriteLine(income.Money);
            }


            writer.Close();
        }

        // Если файла ещё нет, список остаётся в исходном состоянии.
        public void LoadData(string fileName, RepositoryIncomesCategories repositoryIncomesCategories)
        {
            if (File.Exists(fileName) == false)
            {
                return;
            }

            StreamReader reader = new StreamReader(fileName);

            // Читаем число записей и восстанавливаем счётчик для следующих добавлений.
            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            _incomes.Clear();

            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());
                
                DateTime occurredAt = DateTime.Parse(reader.ReadLine());
                
                int categoryId = int.Parse(reader.ReadLine());
                // По сохранённому идентификатору находим объект категории в справочнике.
                IncomeCategory category = repositoryIncomesCategories.GetById(categoryId);

                string comment = reader.ReadLine();

                int money = int.Parse(reader.ReadLine());

                _incomes.Add(new Income
                {
                    Id = id,
                    OccurredAt = occurredAt,
                    Category = category,
                    Comment = comment,
                    Money = money
                });

            }

            reader.Close();
        }




    }
}
