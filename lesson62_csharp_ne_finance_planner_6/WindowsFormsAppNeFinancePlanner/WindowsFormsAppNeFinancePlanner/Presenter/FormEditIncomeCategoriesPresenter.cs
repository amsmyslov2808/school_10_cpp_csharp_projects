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

        // Проверяем длину имени после удаления пробельных символов по краям, затем ищем совпадение в справочнике.
        public void AddCategory()
        {
            string name = string.Empty;

            if (PresenterUtils.InputString(_formEditIncomeCategories.textBoxAddCategoryName.Text, 1, 25, out name) == false)
            {
                MessageBox.Show("Ошибка. Название категории должно быть от 1 до 25 символов без табуляции, энтеров, пробелов");
                return;
            }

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

            MessageBox.Show($"Категория '{name}' успешно добавлена");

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

            // Запрещаем удаление категории, пока на неё ссылаются доходы.
            if (_db.GetRepositoryIncomes().HasIncomesByCategoryId(selectedCategory.Id) == true)
            {
                MessageBox.Show("Ошибка. Невозможно удалить категорию, так как она используется в доходах");
                return;
            }

            _db.GetRepositoryIncomesCategories().RemoveCategory(selectedCategory);

            MessageBox.Show($"Категория '{selectedCategory.Name}' успешно удалена");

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

            string newName = string.Empty;

            if (PresenterUtils.InputString(_formEditIncomeCategories.textBoxEditCategoryName.Text, 1, 25, out newName) == false)
            {
                MessageBox.Show("Ошибка. Название категории должно быть от 1 до 25 символов без табуляции, энтеров, пробелов");
                return;
            }

            IncomeCategory findCategory = _db.GetRepositoryIncomesCategories().GetByName(newName);

            if (findCategory != null)
            {
                MessageBox.Show("Ошибка. Категория с таким названием уже существует");
                return;
            }

            // Доходы ссылаются на тот же объект категории. Таблица покажет новое имя при обновлении.
            selectedCategory.Name = newName;

            MessageBox.Show($"Категория успешно переименована в '{newName}'");

            FillListBoxCategories();

            _formEditIncomeCategories.textBoxEditCategoryName.Clear();
        }
    }
}
