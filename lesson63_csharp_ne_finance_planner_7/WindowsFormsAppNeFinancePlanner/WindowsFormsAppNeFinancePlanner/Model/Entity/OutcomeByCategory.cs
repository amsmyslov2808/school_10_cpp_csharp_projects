using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Итоговая сумма расходов по одной категории за выбранный период.
    internal class OutcomeByCategory
    {
        public string CategoryName { get; set; }
        public int TotalMoney { get; set; }
    }
}
