using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.View;

namespace WindowsFormsAppNeFinancePlanner.Presenter
{
    internal class FormEditIncomeCategoriesPresenter
    {
        private FormEditIncomeCategories _formEditIncomeCategories;
        private Db _db;

        public FormEditIncomeCategoriesPresenter(FormEditIncomeCategories formEditIncomeCategories, Db db)
        {
            _formEditIncomeCategories = formEditIncomeCategories;
            _db = db;
        }

        public void FillListBoxCategories()
        {
            _formEditIncomeCategories.listBoxCategories.Items.Clear();

            List<IncomeCategory> categories = _db.GetRepositoryIncomesCategories().GetAllCategories();

            foreach (IncomeCategory category in categories)
            {
                _formEditIncomeCategories.listBoxCategories.Items.Add(category);
            }

            _formEditIncomeCategories.listBoxCategories.DisplayMember = "Name";
        }

        public void AddCategory()
        {
            string name = _formEditIncomeCategories.textBoxAddCategoryName.Text;

            // Названия нужны для выбора в интерфейсе, поэтому проверяем, свободно ли введённое имя.
            IncomeCategory findCategory = _db.GetRepositoryIncomesCategories().GetByName(name);

            if (findCategory != null)
            {
                MessageBox.Show("Ошибка. Категория с таким названием уже существует");
                return;
            }

            _db.GetRepositoryIncomesCategories().AddCategory(new IncomeCategory
            {
                Name = name
            });

            FillListBoxCategories();

            _formEditIncomeCategories.textBoxAddCategoryName.Clear();
        }

        public void DeleteCategory()
        {
            IncomeCategory selectedCategory = (IncomeCategory)_formEditIncomeCategories.listBoxCategories.SelectedItem;

            if (selectedCategory == null)
            {
                MessageBox.Show("Ошибка. Не выбрана категория для удаления");
                return;
            }

            // Если категория используется, её удаление оставит доходы без записи в справочнике.
            if (_db.GetRepositoryIncomes().HasIncomesByCategoryId(selectedCategory.Id) == true)
            {
                MessageBox.Show("Ошибка. Невозможно удалить категорию, так как она используется в доходах");
                return;
            }

            _db.GetRepositoryIncomesCategories().RemoveCategory(selectedCategory);

            FillListBoxCategories();

            _formEditIncomeCategories.textBoxEditCategoryName.Clear();
        }

        public void RenameCategory()
        {
            IncomeCategory selectedCategory = (IncomeCategory)_formEditIncomeCategories.listBoxCategories.SelectedItem;

            if (selectedCategory == null)
            {
                MessageBox.Show("Ошибка. Не выбрана категория для переименования");
                return;
            }

            string newName = _formEditIncomeCategories.textBoxEditCategoryName.Text;

            IncomeCategory findCategory = _db.GetRepositoryIncomesCategories().GetByName(newName);

            if (findCategory != null)
            {
                MessageBox.Show("Ошибка. Категория с таким названием уже существует");
                return;
            }

            // Доходы ссылаются на тот же объект и получат новое название при обновлении таблицы.
            selectedCategory.Name = newName;

            FillListBoxCategories();

            _formEditIncomeCategories.textBoxEditCategoryName.Clear();
        }
    }
}
