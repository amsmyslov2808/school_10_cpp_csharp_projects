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
        // При закрытии окна этот флаг определяет, нужно ли вернуть DialogResult.OK и обновить родительскую форму.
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

        private void FormEditOutcomeCategories_Load(object sender, EventArgs e)
        {
            _presenter = new FormEditOutcomeCategoriesPresenter(this, Db.GetInstance());
            _presenter.FillListBoxCategories();
        }

        private void listBoxCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxCategories.SelectedItem == null)
            {
                return;
            }

            textBoxEditCategoryName.Text = ((OutcomeCategory)listBoxCategories.SelectedItem).Name;
        }
    }
}
