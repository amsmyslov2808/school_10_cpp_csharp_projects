using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    // Хранит доходы в памяти и читает или записывает их в текстовый файл.
    internal class RepositoryIncomes
    {
        // Список доходов в порядке добавления или чтения из файла.
        private List<Income> _incomes;
        // Последний выданный идентификатор. Значение сохраняется между запусками.
        private int _currentId;

        // Начинает с пустого списка. Первый добавленный доход получит идентификатор 1.
        public RepositoryIncomes()
        {
            _incomes = new List<Income>();
            _currentId = 0;
        }

        // Выдаёт новый идентификатор и добавляет доход в список.
        public void AddIncome(Income income)
        {
            _currentId++;
            income.Id = _currentId;

            _incomes.Add(income);
        }

        // Возвращает текущий список доходов для заполнения таблицы.
        public List<Income> GetAllIncomes()
        {
            return _incomes;
        }

        // Перезаписывает файл текущим списком доходов.
        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            // Первые две строки содержат количество записей и последний выданный идентификатор.
            writer.WriteLine(_incomes.Count);
            writer.WriteLine(_currentId);

            // Каждый доход занимает пять строк. Категорию записываем по её идентификатору.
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

        // Загружает доходы и связывает их с уже прочитанными категориями.
        public void LoadData(string fileName, RepositoryIncomesCategories repositoryIncomesCategories)
        {
            // Если файла ещё нет, оставляем список в текущем состоянии.
            if (File.Exists(fileName) == false)
            {
                return;
            }

            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            // Заменяем записи в памяти данными из файла.
            _incomes.Clear();

            // Читаем поля каждого дохода в том же порядке, в котором они были записаны.
            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());
                
                DateTime occurredAt = DateTime.Parse(reader.ReadLine());
                
                int categoryId = int.Parse(reader.ReadLine());
                // По сохранённому идентификатору получаем объект категории из её репозитория.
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
