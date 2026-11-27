using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    // Хранит категории доходов и сохраняет их в текстовый файл.
    internal class RepositoryIncomesCategories
    {
        // Категории, доступные при выборе и загрузке доходов.
        private List<IncomeCategory> _incomesCategories;
        // Последний выданный идентификатор, который сохраняется вместе со списком.
        private int _currentId;

        // Инициализирует пустой список категорий и счётчик идентификаторов.
        public RepositoryIncomesCategories()
        {
            _incomesCategories = new List<IncomeCategory>();
            _currentId = 0;
        }

        // Присваивает категории следующий идентификатор и добавляет её в список.
        public void AddCategory(IncomeCategory category)
        {
            _currentId++;
            category.Id = _currentId;
            _incomesCategories.Add(category);
        }

        // Ищет категорию по сохранённому идентификатору. Если совпадений нет, возвращает null.
        public IncomeCategory GetById(int id)
        {
            foreach (IncomeCategory category in _incomesCategories)
            {
                if (category.Id == id)
                {
                    return category;
                }
            }

            return null;
        }

        // Возвращает текущий список для заполнения выпадающего меню.
        public List<IncomeCategory> GetAllCategories()
        {
            return _incomesCategories;
        }

        // Удаляет переданную категорию из текущего списка.
        public void RemoveCategory(IncomeCategory category)
        {
            _incomesCategories.Remove(category);
        }

        // Перезаписывает файл текущим списком категорий.
        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            // Первые две строки содержат количество категорий и последний выданный идентификатор.
            writer.WriteLine(_incomesCategories.Count);
            writer.WriteLine(_currentId);

            // На каждую категорию приходятся две строки с идентификатором и названием.
            foreach (IncomeCategory category in _incomesCategories)
            {
                writer.WriteLine(category.Id);
                writer.WriteLine(category.Name);
            }

            writer.Close();
        }

        // Читает сохранённые категории или использует начальный набор.
        public void LoadData(string fileName, List<IncomeCategory> mockCategories)
        {
            // При отсутствии файла добавляем начальные категории с новыми идентификаторами.
            if (File.Exists(fileName)==false)
            {
                foreach (IncomeCategory category in mockCategories)
                {
                    AddCategory(category);
                }
                return;
            }

            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            // Заменяем текущий список записями из файла.
            _incomesCategories.Clear();

            // Восстанавливаем каждую категорию с её прежним идентификатором.
            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());
                string name = reader.ReadLine();

                _incomesCategories.Add(new IncomeCategory
                {
                    Id = id,
                    Name = name
                });
            }

            reader.Close();
        }




    }
}
