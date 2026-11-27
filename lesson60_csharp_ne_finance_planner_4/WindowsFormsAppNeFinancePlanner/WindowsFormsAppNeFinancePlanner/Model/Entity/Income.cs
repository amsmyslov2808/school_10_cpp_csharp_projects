using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Модель одной записи дохода.
    internal class Income
    {
        // Уникальный идентификатор записи.
        public int Id { get; set; }
        // Дата и время дохода.
        public DateTime OccurredAt { get; set; }

        // Категория дохода.
        public IncomeCategory Category { get; set; }

        // Пояснение, которое пользователь вводит для этой записи.
        public string Comment { get; set; }

        // Сумма дохода в целых единицах.
        public int Money { get; set; }
    }
}
