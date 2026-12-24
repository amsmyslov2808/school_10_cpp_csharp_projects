using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Один объект хранит итог по категории за выбранный период для диаграммы и отчёта.
    internal class OutcomeByCategory
    {
        public string CategoryName { get; set; }
        public int TotalMoney { get; set; }
    }
}
