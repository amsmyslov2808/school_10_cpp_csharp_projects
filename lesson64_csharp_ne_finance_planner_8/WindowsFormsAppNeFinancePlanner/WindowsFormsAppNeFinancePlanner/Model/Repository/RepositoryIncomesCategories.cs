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
        // Храним последний выданный ID отдельно от числа записей, чтобы после удаления не повторять номера.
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

        public IncomeCategory GetByName(string name)
        {
            foreach (IncomeCategory category in _incomesCategories)
            {
                if (category.Name == name)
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

            writer.WriteLine(_incomesCategories.Count);
            // Вторая строка файла хранит счётчик ID для продолжения нумерации после загрузки.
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
