namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Модель категории расхода.
    public class OutcomeCategory
    {
        // Идентификатор категории для связи с записями.
        public int Id { get; set; }
        // Название категории, отображаемое в интерфейсе.
        public string Name { get; set; }
    }
}