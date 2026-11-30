namespace Voicu_Otilia_Lab2.Models
{
    public class BookData
    {
        public List<Book> Books { get; set; } = new List<Book>();
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<BookCategory> BookCategories { get; set; }
    }
}
