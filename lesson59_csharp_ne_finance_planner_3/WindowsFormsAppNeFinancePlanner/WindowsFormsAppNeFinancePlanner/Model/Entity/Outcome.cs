using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Сущность расхода в Model, аналогичная Income.
    // Пока не подключена к репозиториям и Presenter существующих форм.
    internal class Outcome
    {
        public int Id { get; set; }
        public DateTime OccurredAt { get; set; }

        // Связь расхода с объектом его категории.
        public OutcomeCategory Category { get; set; }

        public string Comment { get; set; }

        public int Money { get; set; }
    }
}
