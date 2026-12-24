using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Presenter;

namespace WindowsFormsAppNeFinancePlanner.View
{
    public partial class FormAddOutcome : Form
    {
        // При закрытии окна этот флаг определяет, нужно ли вернуть DialogResult.OK и обновить родительскую форму.
        private bool hasChanges = false;
        private FormAddOutcomePresenter _presenter;

        public FormAddOutcome()
        {
            InitializeComponent();
        }

        private void FormAddOutcome_Load(object sender, EventArgs e)
        {
            _presenter = new FormAddOutcomePresenter(this, Db.GetInstance());
            _presenter.FillComboBoxCategories();
        }

        private void buttonAddOutcome_Click(object sender, EventArgs e)
        {
            _presenter.AddOutcome();

            hasChanges = true;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonEditCategories_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormEditOutcomeCategories() == DialogResult.OK)
            {
                _presenter.FillComboBoxCategories();

                hasChanges = true;
            }
        }

        private void FormAddOutcome_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hasChanges == true)
            {
                DialogResult = DialogResult.OK;
            }
        }
    }
}
