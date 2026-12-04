namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Категория расхода с идентификатором и отображаемым названием.
    public class OutcomeCategory
    {
        // Идентификатор категории в справочнике.
        public int Id { get; set; }
        // Название категории для интерфейса.
        public string Name { get; set; }
    }
}