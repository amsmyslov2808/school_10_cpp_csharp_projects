using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.View;

namespace WindowsFormsAppNeFinancePlanner.Presenter
{
    // Загружает справочник категорий в окно редактирования.
    internal class FormEditIncomeCategoriesPresenter
    {
        private FormEditIncomeCategories _formEditIncomeCategories;
        private Db _db;

        // Запоминаем форму и хранилище, из которого берём категории.
        public FormEditIncomeCategoriesPresenter(FormEditIncomeCategories formEditIncomeCategories, Db db)
        {
            _formEditIncomeCategories = formEditIncomeCategories;
            _db = db;
        }

        // Очищаем старый список и добавляем все категории из репозитория.
        public void FillListBoxCategories()
        {
            _formEditIncomeCategories.listBoxCategories.Items.Clear();

            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formEditIncomeCategories.listBoxCategories.Items.Add(category);
            }

            // В списке хранятся объекты категорий, а на экране отображается свойство Name.
            _formEditIncomeCategories.listBoxCategories.DisplayMember = "Name";
        }
    }
}
