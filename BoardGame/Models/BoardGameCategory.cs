namespace BoardGame.Models
{
    public class BoardGameCategory
    {
        public int BoardGameId { get; set; }
        public BoardGame BoardGame { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}