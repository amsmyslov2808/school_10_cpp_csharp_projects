using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Сущность Model: одна запись о доходе, без зависимости от интерфейса.
    // Presenter создает ее из полей диалога, репозиторий хранит, другой Presenter выводит в таблицу.
    internal class Income
    {
        // Уникальный в пределах репозитория номер назначается в RepositoryIncomes.AddIncome().
        public int Id { get; set; }
        public DateTime OccurredAt { get; set; }

        // Ссылка на категорию из общего справочника; в таблице показывается Category.Name.
        public IncomeCategory Category { get; set; }

        public string Comment { get; set; }

        public int Money { get; set; }
    }
}
