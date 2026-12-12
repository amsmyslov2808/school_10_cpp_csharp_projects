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
    public partial class FormEditIncomeCategories : Form
    {
        // Флаг отмечает вызов операции, даже если презентер отклонил её при проверке.
        private bool hasChanges = false;
        private FormEditIncomeCategoriesPresenter _presenter;

        public FormEditIncomeCategories()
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

        // Результат OK просит окно добавления дохода перечитать справочник.
        private void FormEditIncomeCategories_FormClosing(object sender, FormClosingEventArgs e)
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

        private void FormEditIncomeCategories_Load(object sender, EventArgs e)
        {
            _presenter = new FormEditIncomeCategoriesPresenter(this, Db.GetInstance());
            _presenter.FillListBoxCategories();
        }

        private void listBoxCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            // При очистке списка событие может сработать без выбранной категории.
            if (listBoxCategories.SelectedItem == null)
            {
                return;
            }

            textBoxEditCategoryName.Text = ((IncomeCategory)listBoxCategories.SelectedItem).Name;
        }
    }
}
