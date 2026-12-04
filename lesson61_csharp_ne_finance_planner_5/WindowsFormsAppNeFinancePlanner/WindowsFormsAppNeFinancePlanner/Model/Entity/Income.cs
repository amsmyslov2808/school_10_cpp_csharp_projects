using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Описание одной записи дохода.
    internal class Income
    {
        // Идентификатор записи.
        public int Id { get; set; }
        // Дата и время дохода.
        public DateTime OccurredAt { get; set; }

        // Ссылка на категорию из справочника.
        public IncomeCategory Category { get; set; }

        // Пояснение, введённое пользователем.
        public string Comment { get; set; }

        // Сумма в целых денежных единицах.
        public int Money { get; set; }
    }
}
