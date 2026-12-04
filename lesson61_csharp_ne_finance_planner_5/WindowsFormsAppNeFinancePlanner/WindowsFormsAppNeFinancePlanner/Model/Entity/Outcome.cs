using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Описание одной записи расхода.
    internal class Outcome
    {
        // Идентификатор записи.
        public int Id { get; set; }
        // Дата и время расхода.
        public DateTime OccurredAt { get; set; }

        // Ссылка на категорию из справочника.
        public OutcomeCategory Category { get; set; }

        // Пояснение, введённое пользователем.
        public string Comment { get; set; }

        // Сумма в целых денежных единицах.
        public int Money { get; set; }
    }
}
