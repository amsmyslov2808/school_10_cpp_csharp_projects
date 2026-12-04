namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Категория дохода с идентификатором и отображаемым названием.
    public class IncomeCategory
    {
        // Идентификатор категории в справочнике.
        public int Id { get; set; }
        // Название категории для интерфейса.
        public string Name { get; set; }
    }
}