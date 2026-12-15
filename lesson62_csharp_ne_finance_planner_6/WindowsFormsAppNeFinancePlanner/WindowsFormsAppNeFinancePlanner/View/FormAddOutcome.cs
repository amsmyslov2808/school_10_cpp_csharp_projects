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
        // Запрашиваем обновление главного окна после попытки добавить расход или после OK из редактора категорий.
        private bool hasChanges = false;
        private FormAddOutcomePresenter _presenter;

        public FormAddOutcome()
        {
            InitializeComponent();
        }

        // Подключаем общий репозиторий через презентер и заполняем список категорий.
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

        // Перечитываем категории, если редактор вернул OK.
        private void buttonEditCategories_Click(object sender, EventArgs e)
        {
            if (_presenter.ShowDialogFormEditOutcomeCategories() == DialogResult.OK)
            {
                _presenter.FillComboBoxCategories();

                hasChanges = true;
            }
        }

        // Передаём запрос на обновление главному окну при любом способе закрытия формы.
        private void FormAddOutcome_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hasChanges == true)
            {
                DialogResult = DialogResult.OK;
            }
        }
    }
}
