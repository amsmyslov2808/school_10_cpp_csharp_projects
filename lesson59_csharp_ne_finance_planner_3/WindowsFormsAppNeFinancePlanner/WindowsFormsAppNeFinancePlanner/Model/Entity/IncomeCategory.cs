namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Категория дохода из Model: используется и в Income.Category, и в списке выбора диалога.
    // ComboBox показывает Name через DisplayMember, сохраняя весь объект в SelectedItem.
    public class IncomeCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}