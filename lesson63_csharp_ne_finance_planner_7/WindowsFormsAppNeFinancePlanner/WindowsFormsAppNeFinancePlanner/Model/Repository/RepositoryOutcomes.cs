using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    internal class RepositoryOutcomes
    {
        private List<Outcome> _outcomes;
        private int _currentId;

        public RepositoryOutcomes()
        {
            _outcomes = new List<Outcome>();
            _currentId = 0;
        }

        public void AddOutcome(Outcome outcome)
        {
            _currentId++;
            outcome.Id = _currentId;

            _outcomes.Add(outcome);
        }

        public List<Outcome> GetAllOutcomes()
        {
            return _outcomes;
        }

        public bool HasOutcomesByCategoryId(int categoryId)
        {
            foreach (Outcome outcome in _outcomes)
            {
                if (outcome.Category.Id == categoryId)
                {
                    return true;
                }
            }
            return false;
        }

        public bool DeleteOutcomeById(int id)
        {
            foreach (Outcome outcome in _outcomes)
            {
                if (outcome.Id == id)
                {
                    _outcomes.Remove(outcome);
                    return true;
                }
            }
            return false;
        }

        public List<Outcome> GetOutcomesByFilters(DateTime startDateTime, DateTime finishDateTime, int categoryId, int moneyFrom, int moneyTo)
        {
            List<Outcome> filteredOutcomes = new List<Outcome>();

            foreach (Outcome outcome in _outcomes)
            {
                if (outcome.OccurredAt < startDateTime || outcome.OccurredAt > finishDateTime)
                {
                    continue;
                }

                // ID 0 соответствует пункту «Все», поэтому пропускаем проверку категории.
                if (categoryId != 0 && outcome.Category.Id != categoryId)
                {
                    continue;
                }

                if (outcome.Money < moneyFrom || outcome.Money > moneyTo)
                {
                    continue;
                }

                filteredOutcomes.Add(outcome);
            }

            return filteredOutcomes;
        }

        // Выборка для вкладки баланса учитывает только период и включает обе его границы.
        public List<Outcome> GetOutcomesFromDateToDate(DateTime startDateTime, DateTime finishDateTime)
        {
            List<Outcome> filteredOutcomes = new List<Outcome>();

            foreach (Outcome outcome in _outcomes)
            {
                if (outcome.OccurredAt < startDateTime || outcome.OccurredAt > finishDateTime)
                {
                    continue;
                }

                filteredOutcomes.Add(outcome);
            }

            return filteredOutcomes;
        }

        public int GetTotalOutcomesMoneyFromDateToDate(DateTime startDateTime, DateTime finishDateTime)
        {
            int totalMoney = 0;

            List<Outcome> filteredOutcomes = GetOutcomesFromDateToDate(startDateTime, finishDateTime);

            foreach (Outcome outcome in filteredOutcomes)
            {
                totalMoney += outcome.Money;
            }

            return totalMoney;
        }

        public List<string> GetDistinctCategoriesFromDateToDate(DateTime startDateTime, DateTime finishDateTime)
        {
            HashSet<string> distinctCategories = new HashSet<string>();

            List<Outcome> filteredOutcomes = GetOutcomesFromDateToDate(startDateTime, finishDateTime);

            foreach (Outcome outcome in filteredOutcomes)
            {
                distinctCategories.Add(outcome.Category.Name);
            }

            return new List<string>(distinctCategories);
        }

        // Берём категории, встречающиеся в операциях за период, и суммируем операции по названию категории.
        public List<OutcomeByCategory> GetOutcomesByCategoryFromDateToDate(DateTime startDateTime, DateTime finishDateTime)
        {
            List<OutcomeByCategory> outcomesByCategory = new List<OutcomeByCategory>();

            List<string> distinctCategories = GetDistinctCategoriesFromDateToDate(startDateTime, finishDateTime);

            List<Outcome> filteredOutcomes = GetOutcomesFromDateToDate(startDateTime, finishDateTime);

            foreach (string categoryName in distinctCategories)
            {
                int totalMoney = 0;

                foreach (Outcome outcome in filteredOutcomes)
                {
                    if (outcome.Category.Name == categoryName)
                    {
                        totalMoney += outcome.Money;
                    }
                }

                outcomesByCategory.Add(new OutcomeByCategory        
                {
                    CategoryName = categoryName,
                    TotalMoney = totalMoney
                });
            }

            return outcomesByCategory;
        }

        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            // В заголовке файла храним число записей и счётчик ID, чтобы продолжить нумерацию после загрузки.
            writer.WriteLine(_outcomes.Count);
            writer.WriteLine(_currentId);

            foreach (Outcome outcome in _outcomes)
            {
                writer.WriteLine(outcome.Id);
                // Формат O сохраняет точность даты и сведения о часовом поясе независимо от текущей культуры.
                writer.WriteLine(outcome.OccurredAt.ToString("O"));
                writer.WriteLine(outcome.Category.Id);
                // Экранируем обратные косые черты и переносы строк, чтобы весь комментарий занимал одну строку файла.
                string comment = (outcome.Comment ?? string.Empty).Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n");
                writer.WriteLine(comment);
                writer.WriteLine(outcome.Money);
            }


            writer.Close();
        }

        public void LoadData(string fileName, RepositoryOutcomesCategories repositoryOutcomesCategories)
        {
            if (File.Exists(fileName) == false)
            {
                SaveData(fileName);
                return;
            }

            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            _outcomes.Clear();

            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());
                
                DateTime occurredAt = DateTime.Parse(reader.ReadLine(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
                
                int categoryId = int.Parse(reader.ReadLine());
                // Восстанавливаем ссылку на категорию из общего справочника по сохранённому ID.
                OutcomeCategory category = repositoryOutcomesCategories.GetById(categoryId);

                // Восстанавливаем исходные переносы строк и обратные косые черты.
                string comment = Regex.Unescape(reader.ReadLine());

                int money = int.Parse(reader.ReadLine());

                _outcomes.Add(new Outcome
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
