using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Модель одной записи расхода.
    internal class Outcome
    {
        // Уникальный идентификатор записи.
        public int Id { get; set; }
        // Дата и время расхода.
        public DateTime OccurredAt { get; set; }

        // Категория расхода.
        public OutcomeCategory Category { get; set; }

        // Пояснение, которое пользователь вводит для этой записи.
        public string Comment { get; set; }

        // Сумма расхода в целых единицах.
        public int Money { get; set; }
    }
}
