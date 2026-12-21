using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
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
            _currentId++;
            category.Id = _currentId;
            _outcomesCategories.Add(category);
        }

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

        public List<OutcomeCategory> GetAllCategories()
        {
            return _outcomesCategories;
        }

        public void RemoveCategory(OutcomeCategory category)
        {
            _outcomesCategories.Remove(category);
        }

        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            writer.WriteLine(_outcomesCategories.Count);
            // Сохраняем счётчик отдельно от числа категорий, чтобы не переиспользовать ID после удаления.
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
            if (File.Exists(fileName)==false)
            {
                // Если файла ещё нет, подставляем стандартный набор категорий.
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
