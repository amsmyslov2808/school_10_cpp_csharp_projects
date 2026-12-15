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
    // Проверяет операции со справочником расходов и обновляет список после правок.
    internal class FormEditOutcomeCategoriesPresenter
    {
        private FormEditOutcomeCategories _formEditOutcomeCategories;
        private Db _db;

        public FormEditOutcomeCategoriesPresenter(FormEditOutcomeCategories formEditOutcomeCategories, Db db)
        {
            _formEditOutcomeCategories = formEditOutcomeCategories;
            _db = db;
        }

        public void FillListBoxCategories()
        {
            _formEditOutcomeCategories.listBoxCategories.Items.Clear();

            List<OutcomeCategory> categories = _db.GetRepositoryOutcomesCategories().GetAllCategories();

            foreach (OutcomeCategory category in categories)
            {
                _formEditOutcomeCategories.listBoxCategories.Items.Add(category);
            }

            // Список показывает имена, сохраняя объекты для переименования и удаления.
            _formEditOutcomeCategories.listBoxCategories.DisplayMember = "Name";
        }

        public void AddCategory()
        {
            // Проверяем длину имени после удаления пробелов по краям, затем ищем совпадение в справочнике.
            string name = string.Empty;

            if (PresenterUtils.InputString(_formEditOutcomeCategories.textBoxAddCategoryName.Text, 1, 25, out name) == false)
            {
                MessageBox.Show("Ошибка. Название категории должно быть от 1 до 25 символов без табуляции, энтеров, пробелов");
                return;
            }

            OutcomeCategory findCategory = _db.GetRepositoryOutcomesCategories().GetByName(name);

            if (findCategory != null)
            {
                MessageBox.Show("Ошибка. Категория с таким названием уже существует");
                return;
            }

            _db.GetRepositoryOutcomesCategories().AddCategory(new OutcomeCategory
            {
                Name = name
            });

            FillListBoxCategories();

            MessageBox.Show($"Категория '{name}' успешно добавлена");

            _formEditOutcomeCategories.textBoxAddCategoryName.Clear();
        }

        public void DeleteCategory()
        {
            OutcomeCategory selectedCategory = (OutcomeCategory)_formEditOutcomeCategories.listBoxCategories.SelectedItem;

            if (selectedCategory == null)
            {
                MessageBox.Show("Ошибка. Не выбрана категория для удаления");
                return;
            }

            // Пока на категорию ссылается расход, её удаление нарушило бы эту связь.
            if (_db.GetRepositoryOutcomes().HasOutcomesByCategoryId(selectedCategory.Id) == true)
            {
                MessageBox.Show("Ошибка. Невозможно удалить категорию, так как она используется в расходах");
                return;
            }

            _db.GetRepositoryOutcomesCategories().RemoveCategory(selectedCategory);

            MessageBox.Show($"Категория '{selectedCategory.Name}' успешно удалена");

            FillListBoxCategories();

            _formEditOutcomeCategories.textBoxEditCategoryName.Clear();
        }

        public void RenameCategory()
        {
            OutcomeCategory selectedCategory = (OutcomeCategory)_formEditOutcomeCategories.listBoxCategories.SelectedItem;

            if (selectedCategory == null)
            {
                MessageBox.Show("Ошибка. Не выбрана категория для переименования");
                return;
            }

            string newName = string.Empty;

            if (PresenterUtils.InputString(_formEditOutcomeCategories.textBoxEditCategoryName.Text, 1, 25, out newName) == false)
            {
                MessageBox.Show("Ошибка. Название категории должно быть от 1 до 25 символов без табуляции, энтеров, пробелов");
                return;
            }

            OutcomeCategory findCategory = _db.GetRepositoryOutcomesCategories().GetByName(newName);

            if (findCategory != null)
            {
                MessageBox.Show("Ошибка. Категория с таким названием уже существует");
                return;
            }

            // Расходы ссылаются на тот же объект и при обновлении таблицы покажут новое имя.
            selectedCategory.Name = newName;

            MessageBox.Show($"Категория успешно переименована в '{newName}'");

            FillListBoxCategories();

            _formEditOutcomeCategories.textBoxEditCategoryName.Clear();
        }
    }
}
