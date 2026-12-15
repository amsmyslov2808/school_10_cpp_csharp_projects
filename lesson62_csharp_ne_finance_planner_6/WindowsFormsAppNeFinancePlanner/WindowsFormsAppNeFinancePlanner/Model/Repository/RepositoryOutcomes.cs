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
    // Хранит расходы в памяти и читает их из файла, в котором каждое поле занимает отдельную строку.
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
            // Новая запись получает следующий ID. Удаление старых записей не меняет счётчик.
            _currentId++;
            outcome.Id = _currentId;

            _outcomes.Add(outcome);
        }

        // Возвращает текущий список расходов, включая записи за пределами фильтров.
        public List<Outcome> GetAllOutcomes()
        {
            return _outcomes;
        }

        // Проверяем ссылки на категорию перед её удалением из справочника.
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

        // Удаляем расход по его ID и сообщаем, была ли найдена запись.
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

        // Оставляем расходы, которые попадают в оба диапазона с учётом их границ.
        public List<Outcome> GetOutcomesByFilters(DateTime startDateTime, DateTime finishDateTime, int categoryId, int moneyFrom, int moneyTo)
        {
            List<Outcome> filteredOutcomes = new List<Outcome>();

            foreach (Outcome outcome in _outcomes)
            {
                if (outcome.OccurredAt < startDateTime || outcome.OccurredAt > finishDateTime)
                {
                    continue;
                }

                // ID 0 соответствует пункту «Все» и отключает фильтр по категории.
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

        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            // Первые две строки содержат число записей и последний выданный ID.
            writer.WriteLine(_outcomes.Count);
            writer.WriteLine(_currentId);

            foreach (Outcome outcome in _outcomes)
            {
                writer.WriteLine(outcome.Id);
                // Формат O сохраняет точность даты и сведения о часовом поясе, если они есть.
                writer.WriteLine(outcome.OccurredAt.ToString("O"));
                // Связываем расход со справочником по ID категории.
                writer.WriteLine(outcome.Category.Id);
                // Экранируем обратные косые черты и переводы строк, чтобы комментарий занял одну строку файла.
                string comment = (outcome.Comment ?? string.Empty).Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n");
                writer.WriteLine(comment);
                writer.WriteLine(outcome.Money);
            }


            writer.Close();
        }

        public void LoadData(string fileName, RepositoryOutcomesCategories repositoryOutcomesCategories)
        {
            // При первом запуске создаём файл с пустым списком расходов.
            if (File.Exists(fileName) == false)
            {
                SaveData(fileName);
                return;
            }

            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            // Заменяем список в памяти записями из файла.
            _outcomes.Clear();

            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());

                DateTime occurredAt = DateTime.Parse(reader.ReadLine(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

                int categoryId = int.Parse(reader.ReadLine());
                OutcomeCategory category = repositoryOutcomesCategories.GetById(categoryId);

                // Восстанавливаем переносы строк и обратные косые черты в комментарии.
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
