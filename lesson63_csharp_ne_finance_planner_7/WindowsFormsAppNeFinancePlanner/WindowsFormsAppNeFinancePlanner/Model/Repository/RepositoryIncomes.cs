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
            _currentId++;
            income.Id = _currentId;

            _incomes.Add(income);
        }

        public List<Income> GetAllIncomes()
        {
            return _incomes;
        }

        public bool HasIncomesByCategoryId(int categoryId)
        {
            foreach (Income income in _incomes)
            {
                if (income.Category.Id == categoryId)
                {
                    return true;
                }
            }
            return false;
        }
       
        public bool DeleteIncomeById(int id)
        {
            foreach (Income income in _incomes)
            {
                if (income.Id == id)
                {
                    _incomes.Remove(income);
                    return true;
                }
            }
            return false;
        }

        public List<Income> GetIncomesByFilters(DateTime startDateTime, DateTime finishDateTime, int categoryId, int moneyFrom, int moneyTo)
        {
            List<Income> filteredIncomes = new List<Income>();

            foreach (Income income in _incomes)
            {
                if (income.OccurredAt < startDateTime || income.OccurredAt > finishDateTime)
                {
                    continue;
                }

                // ID 0 соответствует пункту «Все», поэтому пропускаем проверку категории.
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

        // Выборка для вкладки баланса учитывает только период и включает обе его границы.
        public List<Income> GetIncomesFromDateToDate(DateTime startDateTime, DateTime finishDateTime)
        {
            List<Income> filteredIncomes = new List<Income>();

            foreach (Income income in _incomes)
            {
                if (income.OccurredAt < startDateTime || income.OccurredAt > finishDateTime)
                {
                    continue;
                }

                filteredIncomes.Add(income);
            }

            return filteredIncomes;
        }

        public int GetTotalIncomesMoneyFromDateToDate(DateTime startDateTime, DateTime finishDateTime)
        {
            int totalMoney = 0;
            
            List<Income> filteredIncomes = GetIncomesFromDateToDate(startDateTime, finishDateTime);

            foreach (Income income in filteredIncomes)
            {
                totalMoney += income.Money;
            }

            return totalMoney;
        }

        public List<string> GetDistinctCategoriesFromDateToDate(DateTime startDateTime, DateTime finishDateTime)
        {
            HashSet<string> distinctCategories = new HashSet<string>();
            
            List<Income> filteredIncomes = GetIncomesFromDateToDate(startDateTime, finishDateTime);

            foreach (Income income in filteredIncomes)
            {
                distinctCategories.Add(income.Category.Name);
            }

            return new List<string>(distinctCategories);
        }

        // Берём категории, встречающиеся в операциях за период, и суммируем операции по названию категории.
        public List<IncomeByCategory> GetIncomesByCategoryFromDateToDate(DateTime startDateTime, DateTime finishDateTime)
        {
            List<IncomeByCategory> incomesByCategory = new List<IncomeByCategory>();

            List<string> distinctCategories = GetDistinctCategoriesFromDateToDate(startDateTime, finishDateTime);

            List<Income> filteredIncomes = GetIncomesFromDateToDate(startDateTime, finishDateTime);

            foreach (string categoryName in distinctCategories)
            {
                int totalMoney = 0;
               
                foreach (Income income in filteredIncomes)
                {
                    if (income.Category.Name == categoryName)
                    {
                        totalMoney += income.Money;
                    }
                }

                incomesByCategory.Add(new IncomeByCategory
                {
                    CategoryName = categoryName,
                    TotalMoney = totalMoney
                });
            }

            return incomesByCategory;
        }


        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            // В заголовке файла храним число записей и счётчик ID, чтобы продолжить нумерацию после загрузки.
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
                // Восстанавливаем ссылку на категорию из общего справочника по сохранённому ID.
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
