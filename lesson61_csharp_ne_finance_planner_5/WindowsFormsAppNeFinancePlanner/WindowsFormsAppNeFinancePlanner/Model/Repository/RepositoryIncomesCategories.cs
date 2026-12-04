using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    // Хранит категории доходов в памяти и сохраняет их в текстовом файле.
    internal class RepositoryIncomesCategories
    {
        private List<IncomeCategory> _incomesCategories;
        // Удаление категории не уменьшает счётчик, поэтому её идентификатор не будет выдан повторно.
        private int _currentId;

        // Создаём пустой справочник.
        public RepositoryIncomesCategories()
        {
            _incomesCategories = new List<IncomeCategory>();
            _currentId = 0;
        }

        // Выдаём новый идентификатор и добавляем категорию в справочник.
        public void AddCategory(IncomeCategory category)
        {
            _currentId++;
            category.Id = _currentId;
            _incomesCategories.Add(category);
        }

        // Ищем категорию по идентификатору и возвращаем null, если её нет.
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

        // Возвращаем список категорий для заполнения элементов интерфейса.
        public List<IncomeCategory> GetAllCategories()
        {
            return _incomesCategories;
        }

        // Убираем переданную категорию из списка в памяти.
        public void RemoveCategory(IncomeCategory category)
        {
            _incomesCategories.Remove(category);
        }

        // Записываем число категорий и последний выданный идентификатор, затем пары «идентификатор и название».
        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            writer.WriteLine(_incomesCategories.Count);
            writer.WriteLine(_currentId);

            foreach (IncomeCategory category in _incomesCategories)
            {
                writer.WriteLine(category.Id);
                writer.WriteLine(category.Name);
            }

            writer.Close();
        }

        // При отсутствии файла добавляем начальные категории с новыми идентификаторами.
        public void LoadData(string fileName, List<IncomeCategory> mockCategories)
        {
            if (File.Exists(fileName)==false)
            {
                foreach (IncomeCategory category in mockCategories)
                {
                    AddCategory(category);
                }
                return;
            }

            // Из файла восстанавливаем категории с сохранёнными идентификаторами, на которые ссылаются доходы.
            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            _incomesCategories.Clear();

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
