using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    internal class RepositoryIncomesCategories
    {
        private List<IncomeCategory> _incomesCategories;
        private int _currentId;

        public RepositoryIncomesCategories()
        {
            _incomesCategories = new List<IncomeCategory>();
            _currentId = 0;
        }

        public void AddCategory(IncomeCategory category)
        {
            _currentId++;
            category.Id = _currentId;
            _incomesCategories.Add(category);
        }

        // Этот поиск нужен при загрузке доходов, чтобы восстановить связь записи с категорией.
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

        public List<IncomeCategory> GetAllCategories()
        {
            return _incomesCategories;
        }

        public void RemoveCategory(IncomeCategory category)
        {
            _incomesCategories.Remove(category);
        }

        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            // Сохраняем размер списка и счётчик ID, затем пишем ID и название каждой категории.
            writer.WriteLine(_incomesCategories.Count);
            writer.WriteLine(_currentId);

            foreach (IncomeCategory category in _incomesCategories)
            {
                writer.WriteLine(category.Id);
                writer.WriteLine(category.Name);
            }

            writer.Close();
        }

        public void LoadData(string fileName, List<IncomeCategory> mockCategories)
        {
            // При первом запуске, пока файла нет, заполняем список начальными категориями.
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
