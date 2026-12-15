using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    // Хранит справочник расходов и сохраняет имена категорий вместе с их ID.
    internal class RepositoryOutcomesCategories
    {
        private List<OutcomeCategory> _outcomesCategories;
        private int _currentId;

        public RepositoryOutcomesCategories()
        {
            _outcomesCategories = new List<OutcomeCategory>();
            _currentId = 0;
        }

        public void AddCategory(OutcomeCategory category)
        {
            // Присваиваем новой категории ID, который смогут использовать расходы.
            _currentId++;
            category.Id = _currentId;
            _outcomesCategories.Add(category);
        }

        // При чтении расходов находим общий объект категории по сохранённому ID.
        public OutcomeCategory GetById(int id)
        {
            foreach (OutcomeCategory category in _outcomesCategories)
            {
                if (category.Id == id)
                {
                    return category;
                }
            }

            return null;
        }

        // Перед добавлением и переименованием ищем точное совпадение имени.
        public OutcomeCategory GetByName(string name)
        {
            foreach (OutcomeCategory category in _outcomesCategories)
            {
                if (category.Name == name)
                {
                    return category;
                }
            }

            return null;
        }

        // Возвращает справочник для заполнения списков в формах.
        public List<OutcomeCategory> GetAllCategories()
        {
            return _outcomesCategories;
        }

        // Удаляет переданную категорию после проверки её использования в расходах.
        public void RemoveCategory(OutcomeCategory category)
        {
            _outcomesCategories.Remove(category);
        }

        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            // Записываем число категорий и последний выданный ID для следующего запуска.
            writer.WriteLine(_outcomesCategories.Count);
            writer.WriteLine(_currentId);

            foreach (OutcomeCategory category in _outcomesCategories)
            {
                writer.WriteLine(category.Id);
                writer.WriteLine(category.Name);
            }

            writer.Close();
        }

        public void LoadData(string fileName, List<OutcomeCategory> mockCategories)
        {
            // Используем начальные категории, когда файл справочника ещё отсутствует.
            if (File.Exists(fileName)==false)
            {
                foreach (OutcomeCategory category in mockCategories)
                {
                    AddCategory(category);
                }
                SaveData(fileName);
                return;
            }

            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            // Загружаем категории с сохранёнными ID, чтобы расходы сохранили свои связи.
            _outcomesCategories.Clear();

            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());
                string name = reader.ReadLine();

                _outcomesCategories.Add(new OutcomeCategory
                {
                    Id = id,
                    Name = name
                });
            }

            reader.Close();
        }




    }
}
