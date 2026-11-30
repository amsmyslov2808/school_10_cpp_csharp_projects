namespace WindowsFormsAppNeFinancePlanner.Model.Entity
{
    // Категорию расхода описываем отдельно, чтобы её можно было использовать в разных записях.
    public class OutcomeCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}