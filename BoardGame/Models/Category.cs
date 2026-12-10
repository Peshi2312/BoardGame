namespace BoardGame.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<BoardGameCategory> BoardGameCategories { get; set; } = new List<BoardGameCategory>();
    }
}