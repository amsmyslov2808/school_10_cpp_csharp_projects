using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    internal class RepositoryIncomes
    {
        private List<Income> _incomes;
        private int _currentId;

        public RepositoryIncomes()
        {
            _incomes = new List<Income>();
            _currentId = 0;
        }

        public void AddIncome(Income income)
        {
            // Увеличиваем счётчик, чтобы у каждой новой записи был свой ID.
            _currentId++;
            income.Id = _currentId;

            _incomes.Add(income);
        }

        public List<Income> GetAllIncomes()
        {
            return _incomes;
        }

        public List<Income> GetIncomesByFilters(DateTime startDateTime, DateTime finishDateTime, int categoryId, int moneyFrom, int moneyTo)
        {
            List<Income> filteredIncomes = new List<Income>();

            // Отбираем записи по дате, категории и сумме. Границы даты и суммы включаем.
            foreach (Income income in _incomes)
            {
                if (income.OccurredAt < startDateTime || income.OccurredAt > finishDateTime)
                {
                    continue;
                }

                // ID 0 соответствует пункту «Все»: при нём пропускаем проверку категории.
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

        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            // Первые две строки файла — количество записей и последний выданный ID.
            writer.WriteLine(_incomes.Count);
            writer.WriteLine(_currentId);

            foreach (Income income in _incomes)
            {
                writer.WriteLine(income.Id);
                writer.WriteLine(income.OccurredAt);
                writer.WriteLine(income.Category.Id);
                writer.WriteLine(income.Comment);
                writer.WriteLine(income.Money);
            }


            writer.Close();
        }

        public void LoadData(string fileName, RepositoryIncomesCategories repositoryIncomesCategories)
        {
            if (File.Exists(fileName) == false)
            {
                return;
            }

            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            _incomes.Clear();

            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());
                
                DateTime occurredAt = DateTime.Parse(reader.ReadLine());
                
                int categoryId = int.Parse(reader.ReadLine());
                // В файле хранится ID категории. По нему находим сам объект категории.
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
