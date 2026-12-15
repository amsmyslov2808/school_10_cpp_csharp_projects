using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Presenter;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.View
{
    public partial class FormEditOutcomeCategories : Form
    {
        // Отмечаем попытку правки справочника, даже если презентер отклонил введённые данные.
        private bool hasChanges = false;
        private FormEditOutcomeCategoriesPresenter _presenter;

        public FormEditOutcomeCategories()
        {
            InitializeComponent();
        }

        private void buttonRenameCategory_Click(object sender, EventArgs e)
        {
            _presenter.RenameCategory();

            hasChanges = true;
        }

        private void buttonDeleteCategory_Click(object sender, EventArgs e)
        {
            _presenter.DeleteCategory();

            hasChanges = true;
        }

        private void buttonAddCategory_Click(object sender, EventArgs e)
        {
            _presenter.AddCategory();

            hasChanges = true;
        }

        // Результат OK просит окно добавления расхода перечитать справочник.
        private void FormEditOutcomeCategories_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hasChanges == true)
            {
                DialogResult = DialogResult.OK;
            }
        }

        private void buttonCloseForm_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Создаём презентер и показываем категории из общего справочника.
        private void FormEditOutcomeCategories_Load(object sender, EventArgs e)
        {
            _presenter = new FormEditOutcomeCategoriesPresenter(this, Db.GetInstance());
            _presenter.FillListBoxCategories();
        }

        private void listBoxCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            // При очистке списка событие может сработать без выбранной категории.
            if (listBoxCategories.SelectedItem == null)
            {
                return;
            }

            // Подставляем текущее имя категории в поле переименования.
            textBoxEditCategoryName.Text = ((OutcomeCategory)listBoxCategories.SelectedItem).Name;
        }
    }
}
