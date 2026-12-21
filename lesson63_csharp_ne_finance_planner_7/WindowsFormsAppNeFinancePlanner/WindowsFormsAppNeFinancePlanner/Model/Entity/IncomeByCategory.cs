using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Итоговая сумма доходов одной категории за выбранный период. Соответствует одному сектору диаграммы.
    internal class IncomeByCategory
    {
        public string CategoryName { get; set; }
        public int TotalMoney { get; set; }
    }
}
